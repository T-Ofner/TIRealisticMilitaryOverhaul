using System;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000674 RID: 1652
	[Flags]
	internal enum LegacyHandlerFlags : uint
	{
		// Token: 0x040034BA RID: 13498
		HandlerReg = 1U,
		// Token: 0x040034BB RID: 13499
		HandlerMem = 2U,
		// Token: 0x040034BC RID: 13500
		Handler66Reg = 4U,
		// Token: 0x040034BD RID: 13501
		Handler66Mem = 8U,
		// Token: 0x040034BE RID: 13502
		HandlerF3Reg = 16U,
		// Token: 0x040034BF RID: 13503
		HandlerF3Mem = 32U,
		// Token: 0x040034C0 RID: 13504
		HandlerF2Reg = 64U,
		// Token: 0x040034C1 RID: 13505
		HandlerF2Mem = 128U
	}
}
