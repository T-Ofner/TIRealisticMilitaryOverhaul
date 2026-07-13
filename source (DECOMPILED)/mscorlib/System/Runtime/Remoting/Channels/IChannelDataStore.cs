using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007A2 RID: 1954
	[ComVisible(true)]
	public interface IChannelDataStore
	{
		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06004FCD RID: 20429
		string[] ChannelUris { get; }

		// Token: 0x17000D61 RID: 3425
		object this[object key] { get; set; }
	}
}
