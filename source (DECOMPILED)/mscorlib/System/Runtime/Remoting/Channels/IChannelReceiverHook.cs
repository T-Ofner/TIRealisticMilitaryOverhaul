using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007A4 RID: 1956
	[ComVisible(true)]
	public interface IChannelReceiverHook
	{
		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06004FD4 RID: 20436
		string ChannelScheme { get; }

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06004FD5 RID: 20437
		IServerChannelSink ChannelSinkChain { get; }

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06004FD6 RID: 20438
		bool WantsToListen { get; }

		// Token: 0x06004FD7 RID: 20439
		void AddHookChannelUri(string channelUri);
	}
}
