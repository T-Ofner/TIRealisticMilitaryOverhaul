using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x0200078E RID: 1934
	internal class SynchronizedClientContextSink : IMessageSink
	{
		// Token: 0x06004F4B RID: 20299 RVA: 0x0011DB12 File Offset: 0x0011BD12
		public SynchronizedClientContextSink(IMessageSink next, SynchronizationAttribute att)
		{
			this._att = att;
			this._next = next;
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06004F4C RID: 20300 RVA: 0x0011DB28 File Offset: 0x0011BD28
		public IMessageSink NextSink
		{
			get
			{
				return this._next;
			}
		}

		// Token: 0x06004F4D RID: 20301 RVA: 0x0011DB30 File Offset: 0x0011BD30
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			if (this._att.IsReEntrant)
			{
				this._att.ReleaseLock();
				replySink = new SynchronizedContextReplySink(replySink, this._att, true);
			}
			return this._next.AsyncProcessMessage(msg, replySink);
		}

		// Token: 0x06004F4E RID: 20302 RVA: 0x0011DB68 File Offset: 0x0011BD68
		public IMessage SyncProcessMessage(IMessage msg)
		{
			if (this._att.IsReEntrant)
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
				if (this._att.IsReEntrant)
				{
					this._att.AcquireLock();
				}
			}
			return message;
		}

		// Token: 0x04002A39 RID: 10809
		private IMessageSink _next;

		// Token: 0x04002A3A RID: 10810
		private SynchronizationAttribute _att;
	}
}
