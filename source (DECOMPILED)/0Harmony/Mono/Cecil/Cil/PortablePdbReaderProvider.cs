using System;
using System.IO;
using Mono.Cecil.PE;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002DE RID: 734
	internal sealed class PortablePdbReaderProvider : ISymbolReaderProvider
	{
		// Token: 0x060012CA RID: 4810 RVA: 0x0003CAF0 File Offset: 0x0003ACF0
		public ISymbolReader GetSymbolReader(ModuleDefinition module, string fileName)
		{
			Mixin.CheckModule(module);
			Mixin.CheckFileName(fileName);
			FileStream fileStream = File.OpenRead(Mixin.GetPdbFileName(fileName));
			return this.GetSymbolReader(module, Disposable.Owned<Stream>(fileStream), fileStream.Name);
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x0003CB28 File Offset: 0x0003AD28
		public ISymbolReader GetSymbolReader(ModuleDefinition module, Stream symbolStream)
		{
			Mixin.CheckModule(module);
			Mixin.CheckStream(symbolStream);
			return this.GetSymbolReader(module, Disposable.NotOwned<Stream>(symbolStream), symbolStream.GetFileName());
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x0003CB4C File Offset: 0x0003AD4C
		private ISymbolReader GetSymbolReader(ModuleDefinition module, Disposable<Stream> symbolStream, string fileName)
		{
			uint num;
			return new PortablePdbReader(ImageReader.ReadPortablePdb(symbolStream, fileName, out num), module);
		}
	}
}
