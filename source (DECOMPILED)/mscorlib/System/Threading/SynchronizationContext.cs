using System;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Security;
using System.Security.Permissions;

namespace System.Threading
{
	// Token: 0x0200047F RID: 1151
	[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.ControlEvidence | SecurityPermissionFlag.ControlPolicy)]
	public class SynchronizationContext
	{
		// Token: 0x06003649 RID: 13897 RVA: 0x000C8178 File Offset: 0x000C6378
		[SecuritySafeCritical]
		protected void SetWaitNotificationRequired()
		{
			Type type = base.GetType();
			if (SynchronizationContext.s_cachedPreparedType1 != type && SynchronizationContext.s_cachedPreparedType2 != type && SynchronizationContext.s_cachedPreparedType3 != type && SynchronizationContext.s_cachedPreparedType4 != type && SynchronizationContext.s_cachedPreparedType5 != type)
			{
				RuntimeHelpers.PrepareDelegate(new SynchronizationContext.WaitDelegate(this.Wait));
				if (SynchronizationContext.s_cachedPreparedType1 == null)
				{
					SynchronizationContext.s_cachedPreparedType1 = type;
				}
				else if (SynchronizationContext.s_cachedPreparedType2 == null)
				{
					SynchronizationContext.s_cachedPreparedType2 = type;
				}
				else if (SynchronizationContext.s_cachedPreparedType3 == null)
				{
					SynchronizationContext.s_cachedPreparedType3 = type;
				}
				else if (SynchronizationContext.s_cachedPreparedType4 == null)
				{
					SynchronizationContext.s_cachedPreparedType4 = type;
				}
				else if (SynchronizationContext.s_cachedPreparedType5 == null)
				{
					SynchronizationContext.s_cachedPreparedType5 = type;
				}
			}
			this._props |= SynchronizationContextProperties.RequireWaitNotification;
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x000C8260 File Offset: 0x000C6460
		public bool IsWaitNotificationRequired()
		{
			return (this._props & SynchronizationContextProperties.RequireWaitNotification) > SynchronizationContextProperties.None;
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x000C826D File Offset: 0x000C646D
		public virtual void Send(SendOrPostCallback d, object state)
		{
			d(state);
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x000C8276 File Offset: 0x000C6476
		public virtual void Post(SendOrPostCallback d, object state)
		{
			ThreadPool.QueueUserWorkItem(new WaitCallback(d.Invoke), state);
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x00002194 File Offset: 0x00000394
		public virtual void OperationStarted()
		{
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x00002194 File Offset: 0x00000394
		public virtual void OperationCompleted()
		{
		}

		// Token: 0x0600364F RID: 13903 RVA: 0x000C828B File Offset: 0x000C648B
		[CLSCompliant(false)]
		[PrePrepareMethod]
		[SecurityCritical]
		public virtual int Wait(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout)
		{
			if (waitHandles == null)
			{
				throw new ArgumentNullException("waitHandles");
			}
			return SynchronizationContext.WaitHelper(waitHandles, waitAll, millisecondsTimeout);
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x0002126B File Offset: 0x0001F46B
		[CLSCompliant(false)]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[PrePrepareMethod]
		[SecurityCritical]
		protected static int WaitHelper(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x000C82A3 File Offset: 0x000C64A3
		[SecurityCritical]
		public static void SetSynchronizationContext(SynchronizationContext syncContext)
		{
			ExecutionContext mutableExecutionContext = Thread.CurrentThread.GetMutableExecutionContext();
			mutableExecutionContext.SynchronizationContext = syncContext;
			mutableExecutionContext.SynchronizationContextNoFlow = syncContext;
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06003652 RID: 13906 RVA: 0x000C82BC File Offset: 0x000C64BC
		public static SynchronizationContext Current
		{
			get
			{
				return Thread.CurrentThread.GetExecutionContextReader().SynchronizationContext ?? SynchronizationContext.GetThreadLocalContext();
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06003653 RID: 13907 RVA: 0x000C82E4 File Offset: 0x000C64E4
		internal static SynchronizationContext CurrentNoFlow
		{
			[FriendAccessAllowed]
			get
			{
				return Thread.CurrentThread.GetExecutionContextReader().SynchronizationContextNoFlow ?? SynchronizationContext.GetThreadLocalContext();
			}
		}

		// Token: 0x06003654 RID: 13908 RVA: 0x0000A42E File Offset: 0x0000862E
		private static SynchronizationContext GetThreadLocalContext()
		{
			return null;
		}

		// Token: 0x06003655 RID: 13909 RVA: 0x000C830C File Offset: 0x000C650C
		public virtual SynchronizationContext CreateCopy()
		{
			return new SynchronizationContext();
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x000C8313 File Offset: 0x000C6513
		[SecurityCritical]
		private static int InvokeWaitMethodHelper(SynchronizationContext syncContext, IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout)
		{
			return syncContext.Wait(waitHandles, waitAll, millisecondsTimeout);
		}

		// Token: 0x04001CCB RID: 7371
		private SynchronizationContextProperties _props;

		// Token: 0x04001CCC RID: 7372
		private static Type s_cachedPreparedType1;

		// Token: 0x04001CCD RID: 7373
		private static Type s_cachedPreparedType2;

		// Token: 0x04001CCE RID: 7374
		private static Type s_cachedPreparedType3;

		// Token: 0x04001CCF RID: 7375
		private static Type s_cachedPreparedType4;

		// Token: 0x04001CD0 RID: 7376
		private static Type s_cachedPreparedType5;

		// Token: 0x02000480 RID: 1152
		// (Invoke) Token: 0x06003658 RID: 13912
		private delegate int WaitDelegate(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout);
	}
}
