using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x02000031 RID: 49
	public class FactoryFromBinder<TParam1, TParam2, TParam3, TContract> : FactoryFromBinderBase<TContract>
	{
		// Token: 0x0600019C RID: 412 RVA: 0x00004D3C File Offset: 0x00002F3C
		public FactoryFromBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00004D48 File Offset: 0x00002F48
		public ConditionCopyNonLazyBinder FromMethod(Func<DiContainer, TParam1, TParam2, TParam3, TContract> method)
		{
			base.ProviderFunc = (DiContainer container) => new MethodProviderWithContainer<TParam1, TParam2, TParam3, TContract>(method);
			return this;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00004D75 File Offset: 0x00002F75
		public ConditionCopyNonLazyBinder FromFactory<TSubFactory>() where TSubFactory : IFactory<TParam1, TParam2, TParam3, TContract>
		{
			base.ProviderFunc = (DiContainer container) => new FactoryProvider<TParam1, TParam2, TParam3, TContract, TSubFactory>(container, new List<TypeValuePair>());
			return this;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00004D9D File Offset: 0x00002F9D
		public ConditionCopyNonLazyBinder FromIFactoryResolve()
		{
			return this.FromIFactoryResolve(null);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00004DA8 File Offset: 0x00002FA8
		public ConditionCopyNonLazyBinder FromIFactoryResolve(object subIdentifier)
		{
			base.ProviderFunc = (DiContainer container) => new IFactoryResolveProvider<TParam1, TParam2, TParam3, TContract>(container, subIdentifier);
			return new ConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00004DDF File Offset: 0x00002FDF
		public FactorySubContainerBinder<TParam1, TParam2, TParam3, TContract> FromSubContainerResolve()
		{
			return this.FromSubContainerResolve(null);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00004DE8 File Offset: 0x00002FE8
		public FactorySubContainerBinder<TParam1, TParam2, TParam3, TContract> FromSubContainerResolve(object subIdentifier)
		{
			return new FactorySubContainerBinder<TParam1, TParam2, TParam3, TContract>(base.BindInfo, base.FactoryBindInfo, subIdentifier);
		}
	}
}
