using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007A3 RID: 1955
	[ComVisible(true)]
	public interface IChannelReceiver : IChannel
	{
		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06004FD0 RID: 20432
		object ChannelData { get; }

		// Token: 0x06004FD1 RID: 20433
		string[] GetUrlsForUri(string objectURI);

		// Token: 0x06004FD2 RID: 20434
		void StartListening(object data);

		// Token: 0x06004FD3 RID: 20435
		void StopListening(object data);
	}
}
