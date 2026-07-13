using System;

namespace Mono.Cecil
{
	// Token: 0x0200027F RID: 639
	[Flags]
	internal enum MethodDefinitionTreatment
	{
		// Token: 0x04000515 RID: 1301
		None = 0,
		// Token: 0x04000516 RID: 1302
		Abstract = 2,
		// Token: 0x04000517 RID: 1303
		Private = 4,
		// Token: 0x04000518 RID: 1304
		Public = 8,
		// Token: 0x04000519 RID: 1305
		Runtime = 16,
		// Token: 0x0400051A RID: 1306
		InternalCall = 32
	}
}
