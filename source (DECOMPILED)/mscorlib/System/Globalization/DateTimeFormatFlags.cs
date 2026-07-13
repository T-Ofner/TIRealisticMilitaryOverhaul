using System;

namespace System.Globalization
{
	// Token: 0x02000403 RID: 1027
	[Flags]
	internal enum DateTimeFormatFlags
	{
		// Token: 0x0400194E RID: 6478
		None = 0,
		// Token: 0x0400194F RID: 6479
		UseGenitiveMonth = 1,
		// Token: 0x04001950 RID: 6480
		UseLeapYearMonth = 2,
		// Token: 0x04001951 RID: 6481
		UseSpacesInMonthNames = 4,
		// Token: 0x04001952 RID: 6482
		UseHebrewRule = 8,
		// Token: 0x04001953 RID: 6483
		UseSpacesInDayNames = 16,
		// Token: 0x04001954 RID: 6484
		UseDigitPrefixInTokens = 32,
		// Token: 0x04001955 RID: 6485
		NotInitialized = -1
	}
}
