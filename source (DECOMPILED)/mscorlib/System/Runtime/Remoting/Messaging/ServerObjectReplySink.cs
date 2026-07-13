using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000827 RID: 2087
	internal class ServerObjectReplySink : IMessageSink
	{
		// Token: 0x06005376 RID: 21366 RVA: 0x001259C9 File Offset: 0x00123BC9
		public ServerObjectReplySink(ServerIdentity identity, IMessageSink replySink)
		{
			this._replySink = replySink;
			this._identity = identity;
		}

		// Token: 0x06005377 RID: 21367 RVA: 0x001259DF File Offset: 0x00123BDF
		public IMessage SyncProcessMessage(IMessage msg)
		{
			this._identity.NotifyServerDynamicSinks(false, msg, true, true);
			return this._replySink.SyncProcessMessage(msg);
		}

		// Token: 0x06005378 RID: 21368 RVA: 0x00014B5A File Offset: 0x00012D5A
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06005379 RID: 21369 RVA: 0x001259FC File Offset: 0x00123BFC
		public IMessageSink NextSink
		{
			get
			{
				return this._replySink;
			}
		}

		// Token: 0x04002B66 RID: 11110
		private IMessageSink _replySink;

		// Token: 0x04002B67 RID: 11111
		private ServerIdentity _identity;
	}
}
