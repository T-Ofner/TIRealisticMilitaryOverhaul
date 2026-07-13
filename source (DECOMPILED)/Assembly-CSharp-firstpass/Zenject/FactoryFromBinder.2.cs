using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x0200002F RID: 47
	public class FactoryFromBinder<TParam1, TContract> : FactoryFromBinderBase<TContract>
	{
		// Token: 0x0600018E RID: 398 RVA: 0x00004BBC File Offset: 0x00002DBC
		public FactoryFromBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00004BC8 File Offset: 0x00002DC8
		public ConditionCopyNonLazyBinder FromMethod(Func<DiContainer, TParam1, TContract> method)
		{
			base.ProviderFunc = (DiContainer container) => new MethodProviderWithContainer<TParam1, TContract>(method);
			return this;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00004BF5 File Offset: 0x00002DF5
		public ConditionCopyNonLazyBinder FromFactory<TSubFactory>() where TSubFactory : IFactory<TParam1, TContract>
		{
			base.ProviderFunc = (DiContainer container) => new FactoryProvider<TParam1, TContract, TSubFactory>(container, new List<TypeValuePair>());
			return this;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00004C1D File Offset: 0x00002E1D
		public ConditionCopyNonLazyBinder FromIFactoryResolve()
		{
			return this.FromIFactoryResolve(null);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00004C28 File Offset: 0x00002E28
		public ConditionCopyNonLazyBinder FromIFactoryResolve(object subIdentifier)
		{
			base.ProviderFunc = (DiContainer container) => new IFactoryResolveProvider<TParam1, TContract>(container, subIdentifier);
			return new ConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00004C5F File Offset: 0x00002E5F
		public FactorySubContainerBinder<TParam1, TContract> FromSubContainerResolve()
		{
			return this.FromSubContainerResolve(null);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00004C68 File Offset: 0x00002E68
		public FactorySubContainerBinder<TParam1, TContract> FromSubContainerResolve(object subIdentifier)
		{
			return new FactorySubContainerBinder<TParam1, TContract>(base.BindInfo, base.FactoryBindInfo, subIdentifier);
		}
	}
}
