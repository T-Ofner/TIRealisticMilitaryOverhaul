using System;
using System.Collections;

namespace System.Security.AccessControl
{
	// Token: 0x020005D0 RID: 1488
	public sealed class AuthorizationRuleCollection : ReadOnlyCollectionBase
	{
		// Token: 0x0600418E RID: 16782 RVA: 0x000E9147 File Offset: 0x000E7347
		public AuthorizationRuleCollection()
		{
		}

		// Token: 0x0600418F RID: 16783 RVA: 0x000E914F File Offset: 0x000E734F
		internal AuthorizationRuleCollection(AuthorizationRule[] rules)
		{
			base.InnerList.AddRange(rules);
		}

		// Token: 0x06004190 RID: 16784 RVA: 0x000E9163 File Offset: 0x000E7363
		public void AddRule(AuthorizationRule rule)
		{
			base.InnerList.Add(rule);
		}

		// Token: 0x17000AE2 RID: 2786
		public AuthorizationRule this[int index]
		{
			get
			{
				return (AuthorizationRule)base.InnerList[index];
			}
		}

		// Token: 0x06004192 RID: 16786 RVA: 0x000E9185 File Offset: 0x000E7385
		public void CopyTo(AuthorizationRule[] rules, int index)
		{
			base.InnerList.CopyTo(rules, index);
		}
	}
}
