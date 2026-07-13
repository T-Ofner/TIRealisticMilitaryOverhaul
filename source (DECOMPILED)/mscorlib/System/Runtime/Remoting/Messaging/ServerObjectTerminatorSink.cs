using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000826 RID: 2086
	internal class ServerObjectTerminatorSink : IMessageSink
	{
		// Token: 0x06005372 RID: 21362 RVA: 0x00125922 File Offset: 0x00123B22
		public ServerObjectTerminatorSink(IMessageSink nextSink)
		{
			this._nextSink = nextSink;
		}

		// Token: 0x06005373 RID: 21363 RVA: 0x00125934 File Offset: 0x00123B34
		public IMessage SyncProcessMessage(IMessage msg)
		{
			ServerIdentity serverIdentity = (ServerIdentity)RemotingServices.GetMessageTargetIdentity(msg);
			serverIdentity.NotifyServerDynamicSinks(true, msg, false, false);
			IMessage message = this._nextSink.SyncProcessMessage(msg);
			serverIdentity.NotifyServerDynamicSinks(false, msg, false, false);
			return message;
		}

		// Token: 0x06005374 RID: 21364 RVA: 0x00125970 File Offset: 0x00123B70
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			ServerIdentity serverIdentity = (ServerIdentity)RemotingServices.GetMessageTargetIdentity(msg);
			if (serverIdentity.HasServerDynamicSinks)
			{
				serverIdentity.NotifyServerDynamicSinks(true, msg, false, true);
				if (replySink != null)
				{
					replySink = new ServerObjectReplySink(serverIdentity, replySink);
				}
			}
			IMessageCtrl messageCtrl = this._nextSink.AsyncProcessMessage(msg, replySink);
			if (replySink == null)
			{
				serverIdentity.NotifyServerDynamicSinks(false, msg, true, true);
			}
			return messageCtrl;
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06005375 RID: 21365 RVA: 0x001259C1 File Offset: 0x00123BC1
		public IMessageSink NextSink
		{
			get
			{
				return this._nextSink;
			}
		}

		// Token: 0x04002B65 RID: 11109
		private IMessageSink _nextSink;
	}
}
