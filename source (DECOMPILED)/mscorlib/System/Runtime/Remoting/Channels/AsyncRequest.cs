using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007A0 RID: 1952
	internal class AsyncRequest
	{
		// Token: 0x06004FC9 RID: 20425 RVA: 0x0011F21F File Offset: 0x0011D41F
		public AsyncRequest(IMessage msgRequest, IMessageSink replySink)
		{
			this.ReplySink = replySink;
			this.MsgRequest = msgRequest;
		}

		// Token: 0x04002A60 RID: 10848
		internal IMessageSink ReplySink;

		// Token: 0x04002A61 RID: 10849
		internal IMessage MsgRequest;
	}
}
