using System;
using System.Diagnostics.SymbolStore;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x0200032D RID: 813
	internal class SymbolDocumentWriterImpl : ISymbolDocumentWriter, ISourceFile, ICompileUnit
	{
		// Token: 0x06001499 RID: 5273 RVA: 0x000423CE File Offset: 0x000405CE
		public SymbolDocumentWriterImpl(CompileUnitEntry comp_unit)
		{
			this.comp_unit = comp_unit;
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x000193CD File Offset: 0x000175CD
		public void SetCheckSum(Guid algorithmId, byte[] checkSum)
		{
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x000193CD File Offset: 0x000175CD
		public void SetSource(byte[] source)
		{
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x000423DD File Offset: 0x000405DD
		SourceFileEntry ISourceFile.Entry
		{
			get
			{
				return this.comp_unit.SourceFile;
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600149D RID: 5277 RVA: 0x000423EA File Offset: 0x000405EA
		public CompileUnitEntry Entry
		{
			get
			{
				return this.comp_unit;
			}
		}

		// Token: 0x04000A87 RID: 2695
		private CompileUnitEntry comp_unit;
	}
}
