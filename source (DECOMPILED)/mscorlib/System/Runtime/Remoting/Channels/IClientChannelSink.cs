using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007A7 RID: 1959
	[ComVisible(true)]
	public interface IClientChannelSink : IChannelSinkBase
	{
		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06004FDA RID: 20442
		IClientChannelSink NextChannelSink { get; }

		// Token: 0x06004FDB RID: 20443
		void AsyncProcessRequest(IClientChannelSinkStack sinkStack, IMessage msg, ITransportHeaders headers, Stream stream);

		// Token: 0x06004FDC RID: 20444
		void AsyncProcessResponse(IClientResponseChannelSinkStack sinkStack, object state, ITransportHeaders headers, Stream stream);

		// Token: 0x06004FDD RID: 20445
		Stream GetRequestStream(IMessage msg, ITransportHeaders headers);

		// Token: 0x06004FDE RID: 20446
		void ProcessMessage(IMessage msg, ITransportHeaders requestHeaders, Stream requestStream, out ITransportHeaders responseHeaders, out Stream responseStream);
	}
}
