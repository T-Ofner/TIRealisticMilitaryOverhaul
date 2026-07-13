using System;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200064E RID: 1614
	[Flags]
	internal enum EncFlags1 : uint
	{
		// Token: 0x040033EC RID: 13292
		None = 0U,
		// Token: 0x040033ED RID: 13293
		Legacy_OpMask = 127U,
		// Token: 0x040033EE RID: 13294
		Legacy_Op0Shift = 0U,
		// Token: 0x040033EF RID: 13295
		Legacy_Op1Shift = 7U,
		// Token: 0x040033F0 RID: 13296
		Legacy_Op2Shift = 14U,
		// Token: 0x040033F1 RID: 13297
		Legacy_Op3Shift = 21U,
		// Token: 0x040033F2 RID: 13298
		VEX_OpMask = 63U,
		// Token: 0x040033F3 RID: 13299
		VEX_Op0Shift = 0U,
		// Token: 0x040033F4 RID: 13300
		VEX_Op1Shift = 6U,
		// Token: 0x040033F5 RID: 13301
		VEX_Op2Shift = 12U,
		// Token: 0x040033F6 RID: 13302
		VEX_Op3Shift = 18U,
		// Token: 0x040033F7 RID: 13303
		VEX_Op4Shift = 24U,
		// Token: 0x040033F8 RID: 13304
		XOP_OpMask = 31U,
		// Token: 0x040033F9 RID: 13305
		XOP_Op0Shift = 0U,
		// Token: 0x040033FA RID: 13306
		XOP_Op1Shift = 5U,
		// Token: 0x040033FB RID: 13307
		XOP_Op2Shift = 10U,
		// Token: 0x040033FC RID: 13308
		XOP_Op3Shift = 15U,
		// Token: 0x040033FD RID: 13309
		EVEX_OpMask = 31U,
		// Token: 0x040033FE RID: 13310
		EVEX_Op0Shift = 0U,
		// Token: 0x040033FF RID: 13311
		EVEX_Op1Shift = 5U,
		// Token: 0x04003400 RID: 13312
		EVEX_Op2Shift = 10U,
		// Token: 0x04003401 RID: 13313
		EVEX_Op3Shift = 15U,
		// Token: 0x04003402 RID: 13314
		MVEX_OpMask = 15U,
		// Token: 0x04003403 RID: 13315
		MVEX_Op0Shift = 0U,
		// Token: 0x04003404 RID: 13316
		MVEX_Op1Shift = 4U,
		// Token: 0x04003405 RID: 13317
		MVEX_Op2Shift = 8U,
		// Token: 0x04003406 RID: 13318
		MVEX_Op3Shift = 12U,
		// Token: 0x04003407 RID: 13319
		IgnoresRoundingControl = 1073741824U,
		// Token: 0x04003408 RID: 13320
		AmdLockRegBit = 2147483648U
	}
}
