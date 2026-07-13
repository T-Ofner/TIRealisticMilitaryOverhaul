using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x02000422 RID: 1058
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum NumberStyles
	{
		// Token: 0x04001ADE RID: 6878
		None = 0,
		// Token: 0x04001ADF RID: 6879
		AllowLeadingWhite = 1,
		// Token: 0x04001AE0 RID: 6880
		AllowTrailingWhite = 2,
		// Token: 0x04001AE1 RID: 6881
		AllowLeadingSign = 4,
		// Token: 0x04001AE2 RID: 6882
		AllowTrailingSign = 8,
		// Token: 0x04001AE3 RID: 6883
		AllowParentheses = 16,
		// Token: 0x04001AE4 RID: 6884
		AllowDecimalPoint = 32,
		// Token: 0x04001AE5 RID: 6885
		AllowThousands = 64,
		// Token: 0x04001AE6 RID: 6886
		AllowExponent = 128,
		// Token: 0x04001AE7 RID: 6887
		AllowCurrencySymbol = 256,
		// Token: 0x04001AE8 RID: 6888
		AllowHexSpecifier = 512,
		// Token: 0x04001AE9 RID: 6889
		Integer = 7,
		// Token: 0x04001AEA RID: 6890
		HexNumber = 515,
		// Token: 0x04001AEB RID: 6891
		Number = 111,
		// Token: 0x04001AEC RID: 6892
		Float = 167,
		// Token: 0x04001AED RID: 6893
		Currency = 383,
		// Token: 0x04001AEE RID: 6894
		Any = 511
	}
}
