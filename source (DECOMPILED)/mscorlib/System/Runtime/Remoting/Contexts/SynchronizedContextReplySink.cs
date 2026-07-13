using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000790 RID: 1936
	internal class SynchronizedContextReplySink : IMessageSink
	{
		// Token: 0x06004F53 RID: 20307 RVA: 0x0011DC54 File Offset: 0x0011BE54
		public SynchronizedContextReplySink(IMessageSink next, SynchronizationAttribute att, bool newLock)
		{
			this._newLock = newLock;
			this._next = next;
			this._att = att;
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06004F54 RID: 20308 RVA: 0x0011DC71 File Offset: 0x0011BE71
		public IMessageSink NextSink
		{
			get
			{
				return this._next;
			}
		}

		// Token: 0x06004F55 RID: 20309 RVA: 0x00014B5A File Offset: 0x00012D5A
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004F56 RID: 20310 RVA: 0x0011DC7C File Offset: 0x0011BE7C
		public IMessage SyncProcessMessage(IMessage msg)
		{
			if (this._newLock)
			{
				this._att.AcquireLock();
			}
			else
			{
				this._att.ReleaseLock();
			}
			IMessage message;
			try
			{
				message = this._next.SyncProcessMessage(msg);
			}
			finally
			{
				if (this._newLock)
				{
					this._att.ReleaseLock();
				}
			}
			return message;
		}

		// Token: 0x04002A3D RID: 10813
		private IMessageSink _next;

		// Token: 0x04002A3E RID: 10814
		private bool _newLock;

		// Token: 0x04002A3F RID: 10815
		private SynchronizationAttribute _att;
	}
}
