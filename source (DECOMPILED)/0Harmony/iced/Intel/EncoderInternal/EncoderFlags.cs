using System;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000648 RID: 1608
	[Flags]
	internal enum EncoderFlags : uint
	{
		// Token: 0x040033C0 RID: 13248
		None = 0U,
		// Token: 0x040033C1 RID: 13249
		B = 1U,
		// Token: 0x040033C2 RID: 13250
		X = 2U,
		// Token: 0x040033C3 RID: 13251
		R = 4U,
		// Token: 0x040033C4 RID: 13252
		W = 8U,
		// Token: 0x040033C5 RID: 13253
		ModRM = 16U,
		// Token: 0x040033C6 RID: 13254
		Sib = 32U,
		// Token: 0x040033C7 RID: 13255
		REX = 64U,
		// Token: 0x040033C8 RID: 13256
		P66 = 128U,
		// Token: 0x040033C9 RID: 13257
		P67 = 256U,
		// Token: 0x040033CA RID: 13258
		R2 = 512U,
		// Token: 0x040033CB RID: 13259
		Broadcast = 1024U,
		// Token: 0x040033CC RID: 13260
		HighLegacy8BitRegs = 2048U,
		// Token: 0x040033CD RID: 13261
		Displ = 4096U,
		// Token: 0x040033CE RID: 13262
		PF0 = 8192U,
		// Token: 0x040033CF RID: 13263
		RegIsMemory = 16384U,
		// Token: 0x040033D0 RID: 13264
		MustUseSib = 32768U,
		// Token: 0x040033D1 RID: 13265
		VvvvvShift = 27U,
		// Token: 0x040033D2 RID: 13266
		VvvvvMask = 31U
	}
}
