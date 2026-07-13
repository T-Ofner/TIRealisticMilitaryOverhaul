using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x0200078F RID: 1935
	internal class SynchronizedServerContextSink : IMessageSink
	{
		// Token: 0x06004F4F RID: 20303 RVA: 0x0011DBC8 File Offset: 0x0011BDC8
		public SynchronizedServerContextSink(IMessageSink next, SynchronizationAttribute att)
		{
			this._att = att;
			this._next = next;
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06004F50 RID: 20304 RVA: 0x0011DBDE File Offset: 0x0011BDDE
		public IMessageSink NextSink
		{
			get
			{
				return this._next;
			}
		}

		// Token: 0x06004F51 RID: 20305 RVA: 0x0011DBE6 File Offset: 0x0011BDE6
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			this._att.AcquireLock();
			replySink = new SynchronizedContextReplySink(replySink, this._att, false);
			return this._next.AsyncProcessMessage(msg, replySink);
		}

		// Token: 0x06004F52 RID: 20306 RVA: 0x0011DC10 File Offset: 0x0011BE10
		public IMessage SyncProcessMessage(IMessage msg)
		{
			this._att.AcquireLock();
			IMessage message;
			try
			{
				message = this._next.SyncProcessMessage(msg);
			}
			finally
			{
				this._att.ReleaseLock();
			}
			return message;
		}

		// Token: 0x04002A3B RID: 10811
		private IMessageSink _next;

		// Token: 0x04002A3C RID: 10812
		private SynchronizationAttribute _att;
	}
}
