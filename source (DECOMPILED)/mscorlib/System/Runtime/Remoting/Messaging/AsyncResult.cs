using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020007F9 RID: 2041
	[ComVisible(true)]
	[StructLayout(LayoutKind.Sequential)]
	public class AsyncResult : IAsyncResult, IMessageSink, IThreadPoolWorkItem
	{
		// Token: 0x060051D8 RID: 20952 RVA: 0x00002111 File Offset: 0x00000311
		internal AsyncResult()
		{
		}

		// Token: 0x060051D9 RID: 20953 RVA: 0x00121AF0 File Offset: 0x0011FCF0
		internal AsyncResult(WaitCallback cb, object state, bool capture_context)
		{
			this.orig_cb = cb;
			if (capture_context)
			{
				StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMe;
				this.current = ExecutionContext.Capture(ref stackCrawlMark, ExecutionContext.CaptureOptions.IgnoreSyncCtx | ExecutionContext.CaptureOptions.OptimizeDefaultCase);
				cb = delegate
				{
					ExecutionContext.Run(this.current, AsyncResult.ccb, this, true);
				};
			}
			this.async_state = state;
			this.async_delegate = cb;
		}

		// Token: 0x060051DA RID: 20954 RVA: 0x00121B3C File Offset: 0x0011FD3C
		private static void WaitCallback_Context(object state)
		{
			AsyncResult asyncResult = (AsyncResult)state;
			asyncResult.orig_cb(asyncResult.async_state);
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x060051DB RID: 20955 RVA: 0x00121B61 File Offset: 0x0011FD61
		public virtual object AsyncState
		{
			get
			{
				return this.async_state;
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x060051DC RID: 20956 RVA: 0x00121B6C File Offset: 0x0011FD6C
		public virtual WaitHandle AsyncWaitHandle
		{
			get
			{
				WaitHandle waitHandle;
				lock (this)
				{
					if (this.handle == null)
					{
						this.handle = new ManualResetEvent(this.completed);
					}
					waitHandle = this.handle;
				}
				return waitHandle;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x060051DD RID: 20957 RVA: 0x00121BC4 File Offset: 0x0011FDC4
		public virtual bool CompletedSynchronously
		{
			get
			{
				return this.sync_completed;
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x060051DE RID: 20958 RVA: 0x00121BCC File Offset: 0x0011FDCC
		public virtual bool IsCompleted
		{
			get
			{
				return this.completed;
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x060051DF RID: 20959 RVA: 0x00121BD4 File Offset: 0x0011FDD4
		// (set) Token: 0x060051E0 RID: 20960 RVA: 0x00121BDC File Offset: 0x0011FDDC
		public bool EndInvokeCalled
		{
			get
			{
				return this.endinvoke_called;
			}
			set
			{
				this.endinvoke_called = value;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x060051E1 RID: 20961 RVA: 0x00121BE5 File Offset: 0x0011FDE5
		public virtual object AsyncDelegate
		{
			get
			{
				return this.async_delegate;
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x060051E2 RID: 20962 RVA: 0x0000A42E File Offset: 0x0000862E
		public IMessageSink NextSink
		{
			[SecurityCritical]
			get
			{
				return null;
			}
		}

		// Token: 0x060051E3 RID: 20963 RVA: 0x00014B5A File Offset: 0x00012D5A
		[SecurityCritical]
		public virtual IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060051E4 RID: 20964 RVA: 0x00121BED File Offset: 0x0011FDED
		public virtual IMessage GetReplyMessage()
		{
			return this.reply_message;
		}

		// Token: 0x060051E5 RID: 20965 RVA: 0x00121BF5 File Offset: 0x0011FDF5
		public virtual void SetMessageCtrl(IMessageCtrl mc)
		{
			this.message_ctrl = mc;
		}

		// Token: 0x060051E6 RID: 20966 RVA: 0x00121BFE File Offset: 0x0011FDFE
		internal void SetCompletedSynchronously(bool completed)
		{
			this.sync_completed = completed;
		}

		// Token: 0x060051E7 RID: 20967 RVA: 0x00121C08 File Offset: 0x0011FE08
		internal IMessage EndInvoke()
		{
			lock (this)
			{
				if (this.completed)
				{
					return this.reply_message;
				}
			}
			this.AsyncWaitHandle.WaitOne();
			return this.reply_message;
		}

		// Token: 0x060051E8 RID: 20968 RVA: 0x00121C64 File Offset: 0x0011FE64
		[SecurityCritical]
		public virtual IMessage SyncProcessMessage(IMessage msg)
		{
			this.reply_message = msg;
			lock (this)
			{
				this.completed = true;
				if (this.handle != null)
				{
					((ManualResetEvent)this.AsyncWaitHandle).Set();
				}
			}
			if (this.async_callback != null)
			{
				((AsyncCallback)this.async_callback)(this);
			}
			return null;
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x060051E9 RID: 20969 RVA: 0x00121CDC File Offset: 0x0011FEDC
		// (set) Token: 0x060051EA RID: 20970 RVA: 0x00121CE4 File Offset: 0x0011FEE4
		internal MonoMethodMessage CallMessage
		{
			get
			{
				return this.call_message;
			}
			set
			{
				this.call_message = value;
			}
		}

		// Token: 0x060051EB RID: 20971 RVA: 0x00121CED File Offset: 0x0011FEED
		void IThreadPoolWorkItem.ExecuteWorkItem()
		{
			this.Invoke();
		}

		// Token: 0x060051EC RID: 20972 RVA: 0x00002194 File Offset: 0x00000394
		void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x060051ED RID: 20973
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern object Invoke();

		// Token: 0x04002AD8 RID: 10968
		private object async_state;

		// Token: 0x04002AD9 RID: 10969
		private WaitHandle handle;

		// Token: 0x04002ADA RID: 10970
		private object async_delegate;

		// Token: 0x04002ADB RID: 10971
		private IntPtr data;

		// Token: 0x04002ADC RID: 10972
		private object object_data;

		// Token: 0x04002ADD RID: 10973
		private bool sync_completed;

		// Token: 0x04002ADE RID: 10974
		private bool completed;

		// Token: 0x04002ADF RID: 10975
		private bool endinvoke_called;

		// Token: 0x04002AE0 RID: 10976
		private object async_callback;

		// Token: 0x04002AE1 RID: 10977
		private ExecutionContext current;

		// Token: 0x04002AE2 RID: 10978
		private ExecutionContext original;

		// Token: 0x04002AE3 RID: 10979
		private long add_time;

		// Token: 0x04002AE4 RID: 10980
		private MonoMethodMessage call_message;

		// Token: 0x04002AE5 RID: 10981
		private IMessageCtrl message_ctrl;

		// Token: 0x04002AE6 RID: 10982
		private IMessage reply_message;

		// Token: 0x04002AE7 RID: 10983
		private WaitCallback orig_cb;

		// Token: 0x04002AE8 RID: 10984
		internal static ContextCallback ccb = new ContextCallback(AsyncResult.WaitCallback_Context);
	}
}
