using System;
using Mono.Cecil.PE;

namespace Mono.Cecil
{
	// Token: 0x020001D1 RID: 465
	internal sealed class DeferredModuleReader : ModuleReader
	{
		// Token: 0x060008B2 RID: 2226 RVA: 0x0001C9A0 File Offset: 0x0001ABA0
		public DeferredModuleReader(Image image)
			: base(image, ReadingMode.Deferred)
		{
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0001C9AA File Offset: 0x0001ABAA
		protected override void ReadModule()
		{
			this.module.Read<ModuleDefinition>(this.module, delegate(ModuleDefinition _, MetadataReader reader)
			{
				base.ReadModuleManifest(reader);
			});
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x000193CD File Offset: 0x000175CD
		public override void ReadSymbols(ModuleDefinition module)
		{
		}
	}
}
