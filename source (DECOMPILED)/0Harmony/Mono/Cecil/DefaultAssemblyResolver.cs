using System;
using System.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000212 RID: 530
	internal class DefaultAssemblyResolver : BaseAssemblyResolver
	{
		// Token: 0x06000AF7 RID: 2807 RVA: 0x000275B6 File Offset: 0x000257B6
		public DefaultAssemblyResolver()
		{
			this.cache = new Dictionary<string, AssemblyDefinition>(StringComparer.Ordinal);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x000275D0 File Offset: 0x000257D0
		public override AssemblyDefinition Resolve(AssemblyNameReference name)
		{
			Mixin.CheckName(name);
			AssemblyDefinition assemblyDefinition;
			if (this.cache.TryGetValue(name.FullName, out assemblyDefinition))
			{
				return assemblyDefinition;
			}
			assemblyDefinition = base.Resolve(name);
			this.cache[name.FullName] = assemblyDefinition;
			return assemblyDefinition;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00027618 File Offset: 0x00025818
		protected void RegisterAssembly(AssemblyDefinition assembly)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			string fullName = assembly.Name.FullName;
			if (this.cache.ContainsKey(fullName))
			{
				return;
			}
			this.cache[fullName] = assembly;
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0002765C File Offset: 0x0002585C
		protected override void Dispose(bool disposing)
		{
			foreach (AssemblyDefinition assemblyDefinition in this.cache.Values)
			{
				assemblyDefinition.Dispose();
			}
			this.cache.Clear();
			base.Dispose(disposing);
		}

		// Token: 0x0400030B RID: 779
		private readonly IDictionary<string, AssemblyDefinition> cache;
	}
}
