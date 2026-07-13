using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x0200004F RID: 79
	public class FromBinderNonGeneric : FromBinder
	{
		// Token: 0x0600024F RID: 591 RVA: 0x00006CEE File Offset: 0x00004EEE
		public FromBinderNonGeneric(BindInfo bindInfo, BindFinalizerWrapper finalizerWrapper)
			: base(bindInfo, finalizerWrapper)
		{
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00006CF8 File Offset: 0x00004EF8
		public ScopeArgConditionCopyNonLazyBinder FromFactory<TConcrete, TFactory>() where TFactory : IFactory<TConcrete>
		{
			return base.FromFactoryBase<TConcrete, TFactory>();
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00006D00 File Offset: 0x00004F00
		public ScopeArgConditionCopyNonLazyBinder FromMethod<TConcrete>(Func<InjectContext, TConcrete> method)
		{
			return base.FromMethodBase<TConcrete>(method);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00006D09 File Offset: 0x00004F09
		public ScopeArgConditionCopyNonLazyBinder FromMethodMultiple<TConcrete>(Func<InjectContext, IEnumerable<TConcrete>> method)
		{
			return base.FromMethodMultipleBase<TConcrete>(method);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00006D12 File Offset: 0x00004F12
		public ScopeConditionCopyNonLazyBinder FromResolveGetter<TObj, TContract>(Func<TObj, TContract> method)
		{
			return this.FromResolveGetter<TObj, TContract>(null, method);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00006D1C File Offset: 0x00004F1C
		public ScopeConditionCopyNonLazyBinder FromResolveGetter<TObj, TContract>(object identifier, Func<TObj, TContract> method)
		{
			return base.FromResolveGetterBase<TObj, TContract>(identifier, method);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00006D26 File Offset: 0x00004F26
		public ScopeConditionCopyNonLazyBinder FromInstance(object instance)
		{
			return base.FromInstanceBase(instance);
		}
	}
}
