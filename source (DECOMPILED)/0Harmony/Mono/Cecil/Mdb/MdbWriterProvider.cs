using System;
using System.IO;
using Mono.Cecil.Cil;

namespace Mono.Cecil.Mdb
{
	// Token: 0x02000334 RID: 820
	internal sealed class MdbWriterProvider : ISymbolWriterProvider
	{
		// Token: 0x060014B7 RID: 5303 RVA: 0x00042881 File Offset: 0x00040A81
		public ISymbolWriter GetSymbolWriter(ModuleDefinition module, string fileName)
		{
			Mixin.CheckModule(module);
			Mixin.CheckFileName(fileName);
			return new MdbWriter(module, fileName);
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x00042896 File Offset: 0x00040A96
		public ISymbolWriter GetSymbolWriter(ModuleDefinition module, Stream symbolStream)
		{
			throw new NotImplementedException();
		}
	}
}
