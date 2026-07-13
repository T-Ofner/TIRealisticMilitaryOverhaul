using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting
{
	// Token: 0x0200074B RID: 1867
	[ComVisible(true)]
	public interface IChannelInfo
	{
		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06004D3B RID: 19771
		// (set) Token: 0x06004D3C RID: 19772
		object[] ChannelData { get; set; }
	}
}
