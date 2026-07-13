using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Zenject
{
	// Token: 0x0200002A RID: 42
	public class ConventionBindInfo
	{
		// Token: 0x06000159 RID: 345 RVA: 0x0000447B File Offset: 0x0000267B
		public void AddAssemblyFilter(Func<Assembly, bool> predicate)
		{
			this._assemblyFilters.Add(predicate);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00004489 File Offset: 0x00002689
		public void AddTypeFilter(Func<Type, bool> predicate)
		{
			this._typeFilters.Add(predicate);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00004497 File Offset: 0x00002697
		private IEnumerable<Assembly> GetAllAssemblies()
		{
			return AppDomain.CurrentDomain.GetAssemblies();
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000044A4 File Offset: 0x000026A4
		private bool ShouldIncludeAssembly(Assembly assembly)
		{
			return this._assemblyFilters.All<Func<Assembly, bool>>((Func<Assembly, bool> predicate) => predicate(assembly));
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000044D8 File Offset: 0x000026D8
		private bool ShouldIncludeType(Type type)
		{
			return this._typeFilters.All<Func<Type, bool>>((Func<Type, bool> predicate) => predicate(type));
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000450C File Offset: 0x0000270C
		private Type[] GetTypes(Assembly assembly)
		{
			Type[] types;
			if (!ConventionBindInfo._assemblyTypeCache.TryGetValue(assembly, out types))
			{
				types = assembly.GetTypes();
				ConventionBindInfo._assemblyTypeCache[assembly] = types;
			}
			return types;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000453C File Offset: 0x0000273C
		public List<Type> ResolveTypes()
		{
			return this.GetAllAssemblies().Where<Assembly>(new Func<Assembly, bool>(this.ShouldIncludeAssembly)).SelectMany<Assembly, Type>((Assembly assembly) => this.GetTypes(assembly))
				.Where<Type>(new Func<Type, bool>(this.ShouldIncludeType))
				.ToList<Type>();
		}

		// Token: 0x04000039 RID: 57
		private readonly List<Func<Type, bool>> _typeFilters = new List<Func<Type, bool>>();

		// Token: 0x0400003A RID: 58
		private readonly List<Func<Assembly, bool>> _assemblyFilters = new List<Func<Assembly, bool>>();

		// Token: 0x0400003B RID: 59
		private static Dictionary<Assembly, Type[]> _assemblyTypeCache = new Dictionary<Assembly, Type[]>();
	}
}
