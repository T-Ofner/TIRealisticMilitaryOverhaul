using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200005E RID: 94
	public class ScopeNonLazyBinder : NonLazyBinder
	{
		// Token: 0x0600028E RID: 654 RVA: 0x0000704D File Offset: 0x0000524D
		public ScopeNonLazyBinder(BindInfo bindInfo)
			: base(bindInfo)
		{
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00007056 File Offset: 0x00005256
		public NonLazyBinder AsSingle()
		{
			return this.AsSingle(null);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000705F File Offset: 0x0000525F
		public NonLazyBinder AsSingle(object concreteIdentifier)
		{
			Assert.IsNull(base.BindInfo.ConcreteIdentifier);
			base.BindInfo.Scope = ScopeTypes.Singleton;
			base.BindInfo.ConcreteIdentifier = concreteIdentifier;
			return this;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000708A File Offset: 0x0000528A
		public NonLazyBinder AsCached()
		{
			base.BindInfo.Scope = ScopeTypes.Cached;
			return this;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00007099 File Offset: 0x00005299
		public NonLazyBinder AsTransient()
		{
			base.BindInfo.Scope = ScopeTypes.Transient;
			return this;
		}
	}
}
