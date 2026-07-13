using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002F3 RID: 755
	internal enum ImportTargetKind : byte
	{
		// Token: 0x04000999 RID: 2457
		ImportNamespace = 1,
		// Token: 0x0400099A RID: 2458
		ImportNamespaceInAssembly,
		// Token: 0x0400099B RID: 2459
		ImportType,
		// Token: 0x0400099C RID: 2460
		ImportXmlNamespaceWithAlias,
		// Token: 0x0400099D RID: 2461
		ImportAlias,
		// Token: 0x0400099E RID: 2462
		DefineAssemblyAlias,
		// Token: 0x0400099F RID: 2463
		DefineNamespaceAlias,
		// Token: 0x040009A0 RID: 2464
		DefineNamespaceInAssemblyAlias,
		// Token: 0x040009A1 RID: 2465
		DefineTypeAlias
	}
}
