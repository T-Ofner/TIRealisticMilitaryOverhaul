using System;

namespace System.Security
{
	// Token: 0x02000536 RID: 1334
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	public sealed class SecurityRulesAttribute : Attribute
	{
		// Token: 0x06003C36 RID: 15414 RVA: 0x000D9241 File Offset: 0x000D7441
		public SecurityRulesAttribute(SecurityRuleSet ruleSet)
		{
			this.m_ruleSet = ruleSet;
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06003C37 RID: 15415 RVA: 0x000D9250 File Offset: 0x000D7450
		// (set) Token: 0x06003C38 RID: 15416 RVA: 0x000D9258 File Offset: 0x000D7458
		public bool SkipVerificationInFullTrust
		{
			get
			{
				return this.m_skipVerificationInFullTrust;
			}
			set
			{
				this.m_skipVerificationInFullTrust = value;
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06003C39 RID: 15417 RVA: 0x000D9261 File Offset: 0x000D7461
		public SecurityRuleSet RuleSet
		{
			get
			{
				return this.m_ruleSet;
			}
		}

		// Token: 0x04001F34 RID: 7988
		private SecurityRuleSet m_ruleSet;

		// Token: 0x04001F35 RID: 7989
		private bool m_skipVerificationInFullTrust;
	}
}
