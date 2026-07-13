using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000322 RID: 802
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_Assembly))]
	[ClassInterface(ClassInterfaceType.None)]
	[Serializable]
	internal class MonoAssembly : RuntimeAssembly
	{
		// Token: 0x06002345 RID: 9029 RVA: 0x000824A2 File Offset: 0x000806A2
		public override Type GetType(string name, bool throwOnError, bool ignoreCase)
		{
			if (name == null)
			{
				throw new ArgumentNullException(name);
			}
			if (name.Length == 0)
			{
				throw new ArgumentException("name", "Name cannot be empty");
			}
			return base.InternalGetType(null, name, throwOnError, ignoreCase);
		}

		// Token: 0x06002346 RID: 9030 RVA: 0x000824D0 File Offset: 0x000806D0
		public override Module GetModule(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException("Name can't be empty");
			}
			foreach (Module module in this.GetModules(true))
			{
				if (module.ScopeName == name)
				{
					return module;
				}
			}
			return null;
		}

		// Token: 0x06002347 RID: 9031 RVA: 0x00082529 File Offset: 0x00080729
		public override AssemblyName[] GetReferencedAssemblies()
		{
			return Assembly.GetReferencedAssemblies(this);
		}

		// Token: 0x06002348 RID: 9032 RVA: 0x00082534 File Offset: 0x00080734
		public override Module[] GetModules(bool getResourceModules)
		{
			Module[] modulesInternal = this.GetModulesInternal();
			if (!getResourceModules)
			{
				List<Module> list = new List<Module>(modulesInternal.Length);
				foreach (Module module in modulesInternal)
				{
					if (!module.IsResource())
					{
						list.Add(module);
					}
				}
				return list.ToArray();
			}
			return modulesInternal;
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x00082582 File Offset: 0x00080782
		[MonoTODO("Always returns the same as GetModules")]
		public override Module[] GetLoadedModules(bool getResourceModules)
		{
			return this.GetModules(getResourceModules);
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x0008258B File Offset: 0x0008078B
		public override Assembly GetSatelliteAssembly(CultureInfo culture)
		{
			return base.GetSatelliteAssembly(culture, null, true);
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x00082596 File Offset: 0x00080796
		public override Assembly GetSatelliteAssembly(CultureInfo culture, Version version)
		{
			return base.GetSatelliteAssembly(culture, version, true);
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x0600234C RID: 9036 RVA: 0x000825A1 File Offset: 0x000807A1
		[ComVisible(false)]
		public override Module ManifestModule
		{
			get
			{
				return this.GetManifestModule();
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x0600234D RID: 9037 RVA: 0x000825A9 File Offset: 0x000807A9
		public override bool GlobalAssemblyCache
		{
			get
			{
				return base.get_global_assembly_cache();
			}
		}
	}
}
