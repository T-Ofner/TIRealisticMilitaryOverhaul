using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007B2 RID: 1970
	[ComVisible(true)]
	public interface IServerResponseChannelSinkStack
	{
		// Token: 0x06004FF6 RID: 20470
		void AsyncProcessResponse(IMessage msg, ITransportHeaders headers, Stream stream);

		// Token: 0x06004FF7 RID: 20471
		Stream GetResponseStream(IMessage msg, ITransportHeaders headers);
	}
}
