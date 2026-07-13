using System;
using System.Runtime.InteropServices;

namespace System.IO
{
	// Token: 0x020003D3 RID: 979
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum FileAttributes
	{
		// Token: 0x040017D0 RID: 6096
		Archive = 32,
		// Token: 0x040017D1 RID: 6097
		Compressed = 2048,
		// Token: 0x040017D2 RID: 6098
		Device = 64,
		// Token: 0x040017D3 RID: 6099
		Directory = 16,
		// Token: 0x040017D4 RID: 6100
		Encrypted = 16384,
		// Token: 0x040017D5 RID: 6101
		Hidden = 2,
		// Token: 0x040017D6 RID: 6102
		Normal = 128,
		// Token: 0x040017D7 RID: 6103
		NotContentIndexed = 8192,
		// Token: 0x040017D8 RID: 6104
		Offline = 4096,
		// Token: 0x040017D9 RID: 6105
		ReadOnly = 1,
		// Token: 0x040017DA RID: 6106
		ReparsePoint = 1024,
		// Token: 0x040017DB RID: 6107
		SparseFile = 512,
		// Token: 0x040017DC RID: 6108
		System = 4,
		// Token: 0x040017DD RID: 6109
		Temporary = 256,
		// Token: 0x040017DE RID: 6110
		IntegrityStream = 32768,
		// Token: 0x040017DF RID: 6111
		NoScrubData = 131072
	}
}
