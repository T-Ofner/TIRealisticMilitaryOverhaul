using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Zenject
{
	// Token: 0x02000029 RID: 41
	public class ConventionAssemblySelectionBinder
	{
		// Token: 0x0600014D RID: 333 RVA: 0x00004392 File Offset: 0x00002592
		public ConventionAssemblySelectionBinder(ConventionBindInfo bindInfo)
		{
			this.BindInfo = bindInfo;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600014E RID: 334 RVA: 0x000043A1 File Offset: 0x000025A1
		// (set) Token: 0x0600014F RID: 335 RVA: 0x000043A9 File Offset: 0x000025A9
		private protected ConventionBindInfo BindInfo { protected get; private set; }

		// Token: 0x06000150 RID: 336 RVA: 0x000043B2 File Offset: 0x000025B2
		public void FromAllAssemblies()
		{
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000043B4 File Offset: 0x000025B4
		public void FromAssemblyContaining<T>()
		{
			this.FromAssembliesContaining(new Type[] { typeof(T) });
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000043CF File Offset: 0x000025CF
		public void FromAssembliesContaining(params Type[] types)
		{
			this.FromAssembliesContaining(types);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000043D8 File Offset: 0x000025D8
		public void FromAssembliesContaining(IEnumerable<Type> types)
		{
			this.FromAssemblies(types.Select<Type, Assembly>((Type t) => t.Assembly).Distinct<Assembly>());
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000440A File Offset: 0x0000260A
		public void FromThisAssembly()
		{
			this.FromAssemblies(new Assembly[] { Assembly.GetCallingAssembly() });
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00004420 File Offset: 0x00002620
		public void FromAssembly(Assembly assembly)
		{
			this.FromAssemblies(new Assembly[] { assembly });
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00004432 File Offset: 0x00002632
		public void FromAssemblies(params Assembly[] assemblies)
		{
			this.FromAssemblies(assemblies);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000443C File Offset: 0x0000263C
		public void FromAssemblies(IEnumerable<Assembly> assemblies)
		{
			this.BindInfo.AddAssemblyFilter((Assembly assembly) => assemblies.Contains(assembly));
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000446D File Offset: 0x0000266D
		public void FromAssembliesWhere(Func<Assembly, bool> predicate)
		{
			this.BindInfo.AddAssemblyFilter(predicate);
		}
	}
}
