using System;

namespace MonoMod.Core.Utils
{
	// Token: 0x020004C4 RID: 1220
	[Flags]
	internal enum AddressKind
	{
		// Token: 0x040010CA RID: 4298
		Rel32 = 0,
		// Token: 0x040010CB RID: 4299
		Rel64 = 2,
		// Token: 0x040010CC RID: 4300
		Abs32 = 1,
		// Token: 0x040010CD RID: 4301
		Abs64 = 3,
		// Token: 0x040010CE RID: 4302
		PrecodeFixupThunkRel32 = 4,
		// Token: 0x040010CF RID: 4303
		PrecodeFixupThunkRel64 = 6,
		// Token: 0x040010D0 RID: 4304
		PrecodeFixupThunkAbs32 = 5,
		// Token: 0x040010D1 RID: 4305
		PrecodeFixupThunkAbs64 = 7,
		// Token: 0x040010D2 RID: 4306
		Indirect = 8
	}
}
