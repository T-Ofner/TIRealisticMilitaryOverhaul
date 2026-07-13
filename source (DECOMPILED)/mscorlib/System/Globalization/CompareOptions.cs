using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x020003FE RID: 1022
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum CompareOptions
	{
		// Token: 0x0400191C RID: 6428
		None = 0,
		// Token: 0x0400191D RID: 6429
		IgnoreCase = 1,
		// Token: 0x0400191E RID: 6430
		IgnoreNonSpace = 2,
		// Token: 0x0400191F RID: 6431
		IgnoreSymbols = 4,
		// Token: 0x04001920 RID: 6432
		IgnoreKanaType = 8,
		// Token: 0x04001921 RID: 6433
		IgnoreWidth = 16,
		// Token: 0x04001922 RID: 6434
		OrdinalIgnoreCase = 268435456,
		// Token: 0x04001923 RID: 6435
		StringSort = 536870912,
		// Token: 0x04001924 RID: 6436
		Ordinal = 1073741824
	}
}
