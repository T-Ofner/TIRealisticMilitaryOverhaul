using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007A5 RID: 1957
	[ComVisible(true)]
	public interface IChannelSender : IChannel
	{
		// Token: 0x06004FD8 RID: 20440
		IMessageSink CreateMessageSink(string url, object remoteChannelData, out string objectURI);
	}
}
