using System;

namespace Mono.Cecil
{
	// Token: 0x02000219 RID: 537
	[Flags]
	internal enum FieldAttributes : ushort
	{
		// Token: 0x04000326 RID: 806
		FieldAccessMask = 7,
		// Token: 0x04000327 RID: 807
		CompilerControlled = 0,
		// Token: 0x04000328 RID: 808
		Private = 1,
		// Token: 0x04000329 RID: 809
		FamANDAssem = 2,
		// Token: 0x0400032A RID: 810
		Assembly = 3,
		// Token: 0x0400032B RID: 811
		Family = 4,
		// Token: 0x0400032C RID: 812
		FamORAssem = 5,
		// Token: 0x0400032D RID: 813
		Public = 6,
		// Token: 0x0400032E RID: 814
		Static = 16,
		// Token: 0x0400032F RID: 815
		InitOnly = 32,
		// Token: 0x04000330 RID: 816
		Literal = 64,
		// Token: 0x04000331 RID: 817
		NotSerialized = 128,
		// Token: 0x04000332 RID: 818
		SpecialName = 512,
		// Token: 0x04000333 RID: 819
		PInvokeImpl = 8192,
		// Token: 0x04000334 RID: 820
		RTSpecialName = 1024,
		// Token: 0x04000335 RID: 821
		HasFieldMarshal = 4096,
		// Token: 0x04000336 RID: 822
		HasDefault = 32768,
		// Token: 0x04000337 RID: 823
		HasFieldRVA = 256
	}
}
