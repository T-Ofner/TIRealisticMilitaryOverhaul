using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007A1 RID: 1953
	[ComVisible(true)]
	public interface IChannel
	{
		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06004FCA RID: 20426
		string ChannelName { get; }

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06004FCB RID: 20427
		int ChannelPriority { get; }

		// Token: 0x06004FCC RID: 20428
		string Parse(string url, out string objectURI);
	}
}
