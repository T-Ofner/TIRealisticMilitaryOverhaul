using System;

namespace Mono.Cecil
{
	// Token: 0x02000234 RID: 564
	internal interface IMetadataImporterProvider
	{
		// Token: 0x06000C4F RID: 3151
		IMetadataImporter GetMetadataImporter(ModuleDefinition module);
	}
}
