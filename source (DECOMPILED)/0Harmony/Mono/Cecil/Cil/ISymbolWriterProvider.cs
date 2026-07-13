using System;
using System.IO;

namespace Mono.Cecil.Cil
{
	// Token: 0x02000309 RID: 777
	internal interface ISymbolWriterProvider
	{
		// Token: 0x060013B7 RID: 5047
		ISymbolWriter GetSymbolWriter(ModuleDefinition module, string fileName);

		// Token: 0x060013B8 RID: 5048
		ISymbolWriter GetSymbolWriter(ModuleDefinition module, Stream symbolStream);
	}
}
