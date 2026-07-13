using System;

namespace Mono.Cecil
{
	// Token: 0x02000254 RID: 596
	[Flags]
	internal enum MethodSemanticsAttributes : ushort
	{
		// Token: 0x040003F9 RID: 1017
		None = 0,
		// Token: 0x040003FA RID: 1018
		Setter = 1,
		// Token: 0x040003FB RID: 1019
		Getter = 2,
		// Token: 0x040003FC RID: 1020
		Other = 4,
		// Token: 0x040003FD RID: 1021
		AddOn = 8,
		// Token: 0x040003FE RID: 1022
		RemoveOn = 16,
		// Token: 0x040003FF RID: 1023
		Fire = 32
	}
}
