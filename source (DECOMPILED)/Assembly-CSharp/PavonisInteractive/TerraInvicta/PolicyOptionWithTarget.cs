using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000763 RID: 1891
	public class PolicyOptionWithTarget
	{
		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06003958 RID: 14680 RVA: 0x00152D31 File Offset: 0x00150F31
		public TIPolicyOption policy
		{
			get
			{
				return PolicyManager.policies[this.policyType] as TIPolicyOption;
			}
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x00152D48 File Offset: 0x00150F48
		public PolicyOptionWithTarget(TINationState actingNation, TIPolicyOption policy, TIGameState target)
		{
			this.actingNation = actingNation;
			this.policyType = policy.GetPolicyType();
			this.target = target;
		}

		// Token: 0x0600395A RID: 14682 RVA: 0x00152D6A File Offset: 0x00150F6A
		public PolicyOptionWithTarget(TINationState actingNation, PolicyType policyType, TIGameState target)
		{
			this.actingNation = actingNation;
			this.policyType = policyType;
			this.target = target;
		}

		// Token: 0x0600395B RID: 14683 RVA: 0x00152D87 File Offset: 0x00150F87
		public bool AllowAIToUseWithoutGoal()
		{
			return this.SuperNationRelease();
		}

		// Token: 0x0600395C RID: 14684 RVA: 0x00152D90 File Offset: 0x00150F90
		public bool SuperNationRelease()
		{
			return this.policyType == PolicyType.PeacefulBreakupOption && !this.target.ref_nation.extant && this.target.ref_nation.claims.Count > this.actingNation.claims.Count;
		}

		// Token: 0x040024EB RID: 9451
		public TINationState actingNation;

		// Token: 0x040024EC RID: 9452
		public PolicyType policyType;

		// Token: 0x040024ED RID: 9453
		public TIGameState target;
	}
}
