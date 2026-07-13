using System;
using System.IO;

namespace Mono.Cecil.Cil
{
	// Token: 0x0200030A RID: 778
	internal class DefaultSymbolWriterProvider : ISymbolWriterProvider
	{
		// Token: 0x060013B9 RID: 5049 RVA: 0x0003EA68 File Offset: 0x0003CC68
		public ISymbolWriter GetSymbolWriter(ModuleDefinition module, string fileName)
		{
			ISymbolReader symbolReader = module.SymbolReader;
			if (symbolReader == null)
			{
				throw new InvalidOperationException();
			}
			if (module.Image != null && module.Image.HasDebugTables())
			{
				return null;
			}
			return symbolReader.GetWriterProvider().GetSymbolWriter(module, fileName);
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x00003BBE File Offset: 0x00001DBE
		public ISymbolWriter GetSymbolWriter(ModuleDefinition module, Stream symbolStream)
		{
			throw new NotSupportedException();
		}
	}
}
