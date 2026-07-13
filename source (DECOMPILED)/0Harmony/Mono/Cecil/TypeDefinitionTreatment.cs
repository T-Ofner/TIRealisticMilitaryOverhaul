using System;

namespace Mono.Cecil
{
	// Token: 0x0200027D RID: 637
	[Flags]
	internal enum TypeDefinitionTreatment
	{
		// Token: 0x04000504 RID: 1284
		None = 0,
		// Token: 0x04000505 RID: 1285
		KindMask = 15,
		// Token: 0x04000506 RID: 1286
		NormalType = 1,
		// Token: 0x04000507 RID: 1287
		NormalAttribute = 2,
		// Token: 0x04000508 RID: 1288
		UnmangleWindowsRuntimeName = 3,
		// Token: 0x04000509 RID: 1289
		PrefixWindowsRuntimeName = 4,
		// Token: 0x0400050A RID: 1290
		RedirectToClrType = 5,
		// Token: 0x0400050B RID: 1291
		RedirectToClrAttribute = 6,
		// Token: 0x0400050C RID: 1292
		RedirectImplementedMethods = 7,
		// Token: 0x0400050D RID: 1293
		Abstract = 16,
		// Token: 0x0400050E RID: 1294
		Internal = 32
	}
}
