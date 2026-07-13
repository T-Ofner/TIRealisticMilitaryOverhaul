using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002DD RID: 733
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum FieldAttributes
	{
		// Token: 0x040011AB RID: 4523
		FieldAccessMask = 7,
		// Token: 0x040011AC RID: 4524
		PrivateScope = 0,
		// Token: 0x040011AD RID: 4525
		Private = 1,
		// Token: 0x040011AE RID: 4526
		FamANDAssem = 2,
		// Token: 0x040011AF RID: 4527
		Assembly = 3,
		// Token: 0x040011B0 RID: 4528
		Family = 4,
		// Token: 0x040011B1 RID: 4529
		FamORAssem = 5,
		// Token: 0x040011B2 RID: 4530
		Public = 6,
		// Token: 0x040011B3 RID: 4531
		Static = 16,
		// Token: 0x040011B4 RID: 4532
		InitOnly = 32,
		// Token: 0x040011B5 RID: 4533
		Literal = 64,
		// Token: 0x040011B6 RID: 4534
		NotSerialized = 128,
		// Token: 0x040011B7 RID: 4535
		SpecialName = 512,
		// Token: 0x040011B8 RID: 4536
		PinvokeImpl = 8192,
		// Token: 0x040011B9 RID: 4537
		ReservedMask = 38144,
		// Token: 0x040011BA RID: 4538
		RTSpecialName = 1024,
		// Token: 0x040011BB RID: 4539
		HasFieldMarshal = 4096,
		// Token: 0x040011BC RID: 4540
		HasDefault = 32768,
		// Token: 0x040011BD RID: 4541
		HasFieldRVA = 256
	}
}
