using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x02000030 RID: 48
	public class FactoryFromBinder<TParam1, TParam2, TContract> : FactoryFromBinderBase<TContract>
	{
		// Token: 0x06000195 RID: 405 RVA: 0x00004C7C File Offset: 0x00002E7C
		public FactoryFromBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00004C88 File Offset: 0x00002E88
		public ConditionCopyNonLazyBinder FromMethod(Func<DiContainer, TParam1, TParam2, TContract> method)
		{
			base.ProviderFunc = (DiContainer container) => new MethodProviderWithContainer<TParam1, TParam2, TContract>(method);
			return this;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00004CB5 File Offset: 0x00002EB5
		public ConditionCopyNonLazyBinder FromFactory<TSubFactory>() where TSubFactory : IFactory<TParam1, TParam2, TContract>
		{
			base.ProviderFunc = (DiContainer container) => new FactoryProvider<TParam1, TParam2, TContract, TSubFactory>(container, new List<TypeValuePair>());
			return this;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00004CDD File Offset: 0x00002EDD
		public ConditionCopyNonLazyBinder FromIFactoryResolve()
		{
			return this.FromIFactoryResolve(null);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00004CE8 File Offset: 0x00002EE8
		public ConditionCopyNonLazyBinder FromIFactoryResolve(object subIdentifier)
		{
			base.ProviderFunc = (DiContainer container) => new IFactoryResolveProvider<TParam1, TParam2, TContract>(container, subIdentifier);
			return new ConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00004D1F File Offset: 0x00002F1F
		public FactorySubContainerBinder<TParam1, TParam2, TContract> FromSubContainerResolve()
		{
			return this.FromSubContainerResolve(null);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00004D28 File Offset: 0x00002F28
		public FactorySubContainerBinder<TParam1, TParam2, TContract> FromSubContainerResolve(object subIdentifier)
		{
			return new FactorySubContainerBinder<TParam1, TParam2, TContract>(base.BindInfo, base.FactoryBindInfo, subIdentifier);
		}
	}
}
