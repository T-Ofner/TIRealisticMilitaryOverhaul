using System;
using System.Runtime.InteropServices;

namespace Microsoft.Win32
{
	// Token: 0x020000B2 RID: 178
	[ComVisible(true)]
	public enum RegistryValueKind
	{
		// Token: 0x0400062C RID: 1580
		Unknown,
		// Token: 0x0400062D RID: 1581
		String,
		// Token: 0x0400062E RID: 1582
		ExpandString,
		// Token: 0x0400062F RID: 1583
		Binary,
		// Token: 0x04000630 RID: 1584
		DWord,
		// Token: 0x04000631 RID: 1585
		MultiString = 7,
		// Token: 0x04000632 RID: 1586
		QWord = 11,
		// Token: 0x04000633 RID: 1587
		None = -1
	}
}
