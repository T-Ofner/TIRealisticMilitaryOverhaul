using System;

namespace System.Reflection
{
	// Token: 0x020002E8 RID: 744
	[Flags]
	[Serializable]
	internal enum MdSigCallingConvention : byte
	{
		// Token: 0x040011F8 RID: 4600
		CallConvMask = 15,
		// Token: 0x040011F9 RID: 4601
		Default = 0,
		// Token: 0x040011FA RID: 4602
		C = 1,
		// Token: 0x040011FB RID: 4603
		StdCall = 2,
		// Token: 0x040011FC RID: 4604
		ThisCall = 3,
		// Token: 0x040011FD RID: 4605
		FastCall = 4,
		// Token: 0x040011FE RID: 4606
		Vararg = 5,
		// Token: 0x040011FF RID: 4607
		Field = 6,
		// Token: 0x04001200 RID: 4608
		LocalSig = 7,
		// Token: 0x04001201 RID: 4609
		Property = 8,
		// Token: 0x04001202 RID: 4610
		Unmgd = 9,
		// Token: 0x04001203 RID: 4611
		GenericInst = 10,
		// Token: 0x04001204 RID: 4612
		Generic = 16,
		// Token: 0x04001205 RID: 4613
		HasThis = 32,
		// Token: 0x04001206 RID: 4614
		ExplicitThis = 64
	}
}
