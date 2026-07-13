using System;

namespace Mono.Cecil
{
	// Token: 0x0200026F RID: 623
	[Flags]
	internal enum PropertyAttributes : ushort
	{
		// Token: 0x040004CD RID: 1229
		None = 0,
		// Token: 0x040004CE RID: 1230
		SpecialName = 512,
		// Token: 0x040004CF RID: 1231
		RTSpecialName = 1024,
		// Token: 0x040004D0 RID: 1232
		HasDefault = 4096,
		// Token: 0x040004D1 RID: 1233
		Unused = 59903
	}
}
