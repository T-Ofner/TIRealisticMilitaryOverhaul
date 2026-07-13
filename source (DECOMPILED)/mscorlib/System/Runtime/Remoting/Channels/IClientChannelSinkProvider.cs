using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007A8 RID: 1960
	[ComVisible(true)]
	public interface IClientChannelSinkProvider
	{
		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06004FDF RID: 20447
		// (set) Token: 0x06004FE0 RID: 20448
		IClientChannelSinkProvider Next { get; set; }

		// Token: 0x06004FE1 RID: 20449
		IClientChannelSink CreateSink(IChannelSender channel, string url, object remoteChannelData);
	}
}
