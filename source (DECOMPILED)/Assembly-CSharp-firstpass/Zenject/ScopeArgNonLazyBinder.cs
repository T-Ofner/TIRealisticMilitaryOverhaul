using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200005C RID: 92
	public class ScopeArgNonLazyBinder : ArgNonLazyBinder
	{
		// Token: 0x06000284 RID: 644 RVA: 0x00006F97 File Offset: 0x00005197
		public ScopeArgNonLazyBinder(BindInfo bindInfo)
			: base(bindInfo)
		{
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00006FA0 File Offset: 0x000051A0
		public ArgNonLazyBinder AsSingle()
		{
			return this.AsSingle(null);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00006FA9 File Offset: 0x000051A9
		public ArgNonLazyBinder AsSingle(object concreteIdentifier)
		{
			Assert.IsNull(base.BindInfo.ConcreteIdentifier);
			base.BindInfo.Scope = ScopeTypes.Singleton;
			base.BindInfo.ConcreteIdentifier = concreteIdentifier;
			return this;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00006FD4 File Offset: 0x000051D4
		public ArgNonLazyBinder AsCached()
		{
			base.BindInfo.Scope = ScopeTypes.Cached;
			return this;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00006FE3 File Offset: 0x000051E3
		public ArgNonLazyBinder AsTransient()
		{
			base.BindInfo.Scope = ScopeTypes.Transient;
			return this;
		}
	}
}
