using System;
using System.Collections.Generic;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000032 RID: 50
	public class FactoryFromBinder<TParam1, TParam2, TParam3, TParam4, TContract> : FactoryFromBinderBase<TContract>
	{
		// Token: 0x060001A3 RID: 419 RVA: 0x00004DFC File Offset: 0x00002FFC
		public FactoryFromBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00004E08 File Offset: 0x00003008
		public ConditionCopyNonLazyBinder FromMethod(ModestTree.Util.Func<DiContainer, TParam1, TParam2, TParam3, TParam4, TContract> method)
		{
			base.ProviderFunc = (DiContainer container) => new MethodProviderWithContainer<TParam1, TParam2, TParam3, TParam4, TContract>(method);
			return this;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00004E35 File Offset: 0x00003035
		public ConditionCopyNonLazyBinder FromFactory<TSubFactory>() where TSubFactory : IFactory<TParam1, TParam2, TParam3, TParam4, TContract>
		{
			base.ProviderFunc = (DiContainer container) => new FactoryProvider<TParam1, TParam2, TParam3, TParam4, TContract, TSubFactory>(container, new List<TypeValuePair>());
			return this;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00004E5D File Offset: 0x0000305D
		public ConditionCopyNonLazyBinder FromIFactoryResolve()
		{
			return this.FromIFactoryResolve(null);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00004E68 File Offset: 0x00003068
		public ConditionCopyNonLazyBinder FromIFactoryResolve(object subIdentifier)
		{
			base.ProviderFunc = (DiContainer container) => new IFactoryResolveProvider<TParam1, TParam2, TParam3, TParam4, TContract>(container, subIdentifier);
			return new ConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00004E9F File Offset: 0x0000309F
		public FactorySubContainerBinder<TParam1, TParam2, TParam3, TParam4, TContract> FromSubContainerResolve()
		{
			return this.FromSubContainerResolve(null);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00004EA8 File Offset: 0x000030A8
		public FactorySubContainerBinder<TParam1, TParam2, TParam3, TParam4, TContract> FromSubContainerResolve(object subIdentifier)
		{
			return new FactorySubContainerBinder<TParam1, TParam2, TParam3, TParam4, TContract>(base.BindInfo, base.FactoryBindInfo, subIdentifier);
		}
	}
}
