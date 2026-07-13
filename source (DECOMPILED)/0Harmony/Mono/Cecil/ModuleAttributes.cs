using System;

namespace Mono.Cecil
{
	// Token: 0x02000263 RID: 611
	[Flags]
	internal enum ModuleAttributes
	{
		// Token: 0x0400046D RID: 1133
		ILOnly = 1,
		// Token: 0x0400046E RID: 1134
		Required32Bit = 2,
		// Token: 0x0400046F RID: 1135
		ILLibrary = 4,
		// Token: 0x04000470 RID: 1136
		StrongNameSigned = 8,
		// Token: 0x04000471 RID: 1137
		Preferred32Bit = 131072
	}
}
