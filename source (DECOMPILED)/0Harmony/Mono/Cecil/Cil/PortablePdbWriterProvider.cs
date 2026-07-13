using System;
using System.IO;
using Mono.Cecil.PE;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002E2 RID: 738
	internal sealed class PortablePdbWriterProvider : ISymbolWriterProvider
	{
		// Token: 0x060012E4 RID: 4836 RVA: 0x0003CE64 File Offset: 0x0003B064
		public ISymbolWriter GetSymbolWriter(ModuleDefinition module, string fileName)
		{
			Mixin.CheckModule(module);
			Mixin.CheckFileName(fileName);
			FileStream fileStream = File.Open(Mixin.GetPdbFileName(fileName), FileMode.OpenOrCreate, FileAccess.ReadWrite);
			return this.GetSymbolWriter(module, Disposable.Owned<Stream>(fileStream), Disposable.NotOwned<Stream>(null));
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x0003CE9E File Offset: 0x0003B09E
		public ISymbolWriter GetSymbolWriter(ModuleDefinition module, Stream symbolStream)
		{
			Mixin.CheckModule(module);
			Mixin.CheckStream(symbolStream);
			return this.GetSymbolWriter(module, Disposable.Owned<Stream>(new MemoryStream()), Disposable.NotOwned<Stream>(symbolStream));
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0003CEC4 File Offset: 0x0003B0C4
		private ISymbolWriter GetSymbolWriter(ModuleDefinition module, Disposable<Stream> stream, Disposable<Stream> final_stream)
		{
			MetadataBuilder metadataBuilder = new MetadataBuilder(module, this);
			ImageWriter imageWriter = ImageWriter.CreateDebugWriter(module, metadataBuilder, stream);
			return new PortablePdbWriter(metadataBuilder, module, imageWriter, final_stream);
		}
	}
}
