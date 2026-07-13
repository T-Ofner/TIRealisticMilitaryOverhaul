using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x0200040A RID: 1034
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum DateTimeStyles
	{
		// Token: 0x040019E7 RID: 6631
		None = 0,
		// Token: 0x040019E8 RID: 6632
		AllowLeadingWhite = 1,
		// Token: 0x040019E9 RID: 6633
		AllowTrailingWhite = 2,
		// Token: 0x040019EA RID: 6634
		AllowInnerWhite = 4,
		// Token: 0x040019EB RID: 6635
		AllowWhiteSpaces = 7,
		// Token: 0x040019EC RID: 6636
		NoCurrentDateDefault = 8,
		// Token: 0x040019ED RID: 6637
		AdjustToUniversal = 16,
		// Token: 0x040019EE RID: 6638
		AssumeLocal = 32,
		// Token: 0x040019EF RID: 6639
		AssumeUniversal = 64,
		// Token: 0x040019F0 RID: 6640
		RoundtripKind = 128
	}
}
