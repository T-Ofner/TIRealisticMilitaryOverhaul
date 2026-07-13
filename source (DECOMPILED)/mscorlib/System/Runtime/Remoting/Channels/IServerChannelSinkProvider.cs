using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007AF RID: 1967
	[ComVisible(true)]
	public interface IServerChannelSinkProvider
	{
		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06004FED RID: 20461
		// (set) Token: 0x06004FEE RID: 20462
		IServerChannelSinkProvider Next { get; set; }

		// Token: 0x06004FEF RID: 20463
		IServerChannelSink CreateSink(IChannelReceiver channel);

		// Token: 0x06004FF0 RID: 20464
		void GetChannelData(IChannelDataStore channelData);
	}
}
