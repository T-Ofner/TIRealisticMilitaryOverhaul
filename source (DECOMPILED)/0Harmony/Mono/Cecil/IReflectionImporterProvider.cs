using System;

namespace Mono.Cecil
{
	// Token: 0x02000236 RID: 566
	internal interface IReflectionImporterProvider
	{
		// Token: 0x06000C54 RID: 3156
		IReflectionImporter GetReflectionImporter(ModuleDefinition module);
	}
}
