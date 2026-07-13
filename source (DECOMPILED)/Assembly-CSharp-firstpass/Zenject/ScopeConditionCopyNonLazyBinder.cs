using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200005D RID: 93
	public class ScopeConditionCopyNonLazyBinder : ConditionCopyNonLazyBinder
	{
		// Token: 0x06000289 RID: 649 RVA: 0x00006FF2 File Offset: 0x000051F2
		public ScopeConditionCopyNonLazyBinder(BindInfo bindInfo)
			: base(bindInfo)
		{
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00006FFB File Offset: 0x000051FB
		public ConditionCopyNonLazyBinder AsSingle()
		{
			return this.AsSingle(null);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00007004 File Offset: 0x00005204
		public ConditionCopyNonLazyBinder AsSingle(object concreteIdentifier)
		{
			Assert.IsNull(base.BindInfo.ConcreteIdentifier);
			base.BindInfo.Scope = ScopeTypes.Singleton;
			base.BindInfo.ConcreteIdentifier = concreteIdentifier;
			return this;
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000702F File Offset: 0x0000522F
		public ConditionCopyNonLazyBinder AsCached()
		{
			base.BindInfo.Scope = ScopeTypes.Cached;
			return this;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000703E File Offset: 0x0000523E
		public ConditionCopyNonLazyBinder AsTransient()
		{
			base.BindInfo.Scope = ScopeTypes.Transient;
			return this;
		}
	}
}
