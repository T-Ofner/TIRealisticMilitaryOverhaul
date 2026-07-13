using System;

namespace Zenject
{
	// Token: 0x02000059 RID: 89
	public class IdScopeConditionCopyNonLazyBinder : ScopeConditionCopyNonLazyBinder
	{
		// Token: 0x06000278 RID: 632 RVA: 0x00006EE8 File Offset: 0x000050E8
		public IdScopeConditionCopyNonLazyBinder(BindInfo bindInfo)
			: base(bindInfo)
		{
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00006EF1 File Offset: 0x000050F1
		public ScopeConditionCopyNonLazyBinder WithId(object identifier)
		{
			base.BindInfo.Identifier = identifier;
			return this;
		}
	}
}
