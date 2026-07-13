using System;

namespace System.Globalization
{
	// Token: 0x02000416 RID: 1046
	internal enum HebrewNumberParsingState
	{
		// Token: 0x04001A51 RID: 6737
		InvalidHebrewNumber,
		// Token: 0x04001A52 RID: 6738
		NotHebrewDigit,
		// Token: 0x04001A53 RID: 6739
		FoundEndOfHebrewNumber,
		// Token: 0x04001A54 RID: 6740
		ContinueParsing
	}
}
