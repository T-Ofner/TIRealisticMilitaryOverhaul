using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200005B RID: 91
	public class ScopeArgConditionCopyNonLazyBinder : ArgConditionCopyNonLazyBinder
	{
		// Token: 0x0600027F RID: 639 RVA: 0x00006F3C File Offset: 0x0000513C
		public ScopeArgConditionCopyNonLazyBinder(BindInfo bindInfo)
			: base(bindInfo)
		{
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00006F45 File Offset: 0x00005145
		public ArgConditionCopyNonLazyBinder AsSingle()
		{
			return this.AsSingle(null);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00006F4E File Offset: 0x0000514E
		public ArgConditionCopyNonLazyBinder AsSingle(object concreteIdentifier)
		{
			Assert.IsNull(base.BindInfo.ConcreteIdentifier);
			base.BindInfo.Scope = ScopeTypes.Singleton;
			base.BindInfo.ConcreteIdentifier = concreteIdentifier;
			return this;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00006F79 File Offset: 0x00005179
		public ArgConditionCopyNonLazyBinder AsCached()
		{
			base.BindInfo.Scope = ScopeTypes.Cached;
			return this;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00006F88 File Offset: 0x00005188
		public ArgConditionCopyNonLazyBinder AsTransient()
		{
			base.BindInfo.Scope = ScopeTypes.Transient;
			return this;
		}
	}
}
