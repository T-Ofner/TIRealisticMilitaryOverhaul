using System;

namespace Mono.Cecil
{
	// Token: 0x02000214 RID: 532
	[Flags]
	internal enum EventAttributes : ushort
	{
		// Token: 0x04000311 RID: 785
		None = 0,
		// Token: 0x04000312 RID: 786
		SpecialName = 512,
		// Token: 0x04000313 RID: 787
		RTSpecialName = 1024
	}
}
