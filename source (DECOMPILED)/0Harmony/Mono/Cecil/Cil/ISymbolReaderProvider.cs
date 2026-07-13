using System;
using System.IO;

namespace Mono.Cecil.Cil
{
	// Token: 0x02000302 RID: 770
	internal interface ISymbolReaderProvider
	{
		// Token: 0x060013A4 RID: 5028
		ISymbolReader GetSymbolReader(ModuleDefinition module, string fileName);

		// Token: 0x060013A5 RID: 5029
		ISymbolReader GetSymbolReader(ModuleDefinition module, Stream symbolStream);
	}
}
