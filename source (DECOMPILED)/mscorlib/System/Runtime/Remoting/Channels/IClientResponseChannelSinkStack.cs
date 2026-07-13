using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007AC RID: 1964
	[ComVisible(true)]
	public interface IClientResponseChannelSinkStack
	{
		// Token: 0x06004FE4 RID: 20452
		void AsyncProcessResponse(ITransportHeaders headers, Stream stream);

		// Token: 0x06004FE5 RID: 20453
		void DispatchException(Exception e);

		// Token: 0x06004FE6 RID: 20454
		void DispatchReplyMessage(IMessage msg);
	}
}
