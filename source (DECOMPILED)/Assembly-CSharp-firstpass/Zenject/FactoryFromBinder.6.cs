using System;
using System.Collections.Generic;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000033 RID: 51
	public class FactoryFromBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> : FactoryFromBinderBase<TContract>
	{
		// Token: 0x060001AA RID: 426 RVA: 0x00004EBC File Offset: 0x000030BC
		public FactoryFromBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00004EC8 File Offset: 0x000030C8
		public ConditionCopyNonLazyBinder FromMethod(ModestTree.Util.Func<DiContainer, TParam1, TParam2, TParam3, TParam4, TParam5, TContract> method)
		{
			base.ProviderFunc = (DiContainer container) => new MethodProviderWithContainer<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>(method);
			return this;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00004EF5 File Offset: 0x000030F5
		public ConditionCopyNonLazyBinder FromFactory<TSubFactory>() where TSubFactory : IFactory<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>
		{
			base.ProviderFunc = (DiContainer container) => new FactoryProvider<TParam1, TParam2, TParam3, TParam4, TParam5, TContract, TSubFactory>(container, new List<TypeValuePair>());
			return this;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00004F1D File Offset: 0x0000311D
		public ConditionCopyNonLazyBinder FromIFactoryResolve()
		{
			return this.FromIFactoryResolve(null);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00004F28 File Offset: 0x00003128
		public ConditionCopyNonLazyBinder FromIFactoryResolve(object subIdentifier)
		{
			base.ProviderFunc = (DiContainer container) => new IFactoryResolveProvider<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>(container, subIdentifier);
			return new ConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00004F5F File Offset: 0x0000315F
		public FactorySubContainerBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> FromSubContainerResolve()
		{
			return this.FromSubContainerResolve(null);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00004F68 File Offset: 0x00003168
		public FactorySubContainerBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> FromSubContainerResolve(object subIdentifier)
		{
			return new FactorySubContainerBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>(base.BindInfo, base.FactoryBindInfo, subIdentifier);
		}
	}
}
