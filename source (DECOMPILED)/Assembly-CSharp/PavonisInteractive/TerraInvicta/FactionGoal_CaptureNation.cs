using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000722 RID: 1826
	public abstract class FactionGoal_CaptureNation : FactionGoal_Nation
	{
		// Token: 0x06002D47 RID: 11591 RVA: 0x000F8957 File Offset: 0x000F6B57
		public override bool NationPrioritiesGoal()
		{
			return true;
		}

		// Token: 0x06002D48 RID: 11592 RVA: 0x000F895A File Offset: 0x000F6B5A
		public override bool NationMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002D49 RID: 11593 RVA: 0x000F895D File Offset: 0x000F6B5D
		public override TIGameState actor()
		{
			if (!(base.nation.executiveFaction == this.faction))
			{
				return this.faction.ref_gameState;
			}
			return base.nation.ref_gameState;
		}

		// Token: 0x06002D4A RID: 11594 RVA: 0x000F898E File Offset: 0x000F6B8E
		public override TIGameState target()
		{
			return base.nation;
		}

		// Token: 0x06002D4B RID: 11595 RVA: 0x000F8996 File Offset: 0x000F6B96
		public override TIGameState location()
		{
			return base.nation.capital;
		}

		// Token: 0x06002D4C RID: 11596 RVA: 0x000F89A3 File Offset: 0x000F6BA3
		public override TIGameState goalProduct()
		{
			return base.nation;
		}

		// Token: 0x06002D4D RID: 11597 RVA: 0x000F89AB File Offset: 0x000F6BAB
		public override bool ValidNewGoal()
		{
			return !this.ShouldDiscardGoal() && !this.GoalFulfilled();
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x000F89C0 File Offset: 0x000F6BC0
		public override bool InProgress()
		{
			return base.nation.CountFactionControlPoints(this.faction, true, true, true) > 0;
		}

		// Token: 0x06002D4F RID: 11599 RVA: 0x000F89D9 File Offset: 0x000F6BD9
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.nation == null || !base.nation.extant;
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x000F8A02 File Offset: 0x000F6C02
		public override bool GoalFulfilled()
		{
			return base.nation.CouncilControlPointFraction(this.faction, true, true) >= 1f;
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06002D51 RID: 11601 RVA: 0x000F8A21 File Offset: 0x000F6C21
		public override List<Type> armyOperations
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06002D52 RID: 11602 RVA: 0x000F8A24 File Offset: 0x000F6C24
		public override List<PolicyType> policiesAsNation
		{
			get
			{
				return PolicyManager.RegularPolicyNames_SetPolicy;
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06002D53 RID: 11603 RVA: 0x000F8A2B File Offset: 0x000F6C2B
		public override List<PolicyType> factionLevelPoliciesAsNation
		{
			get
			{
				return PolicyManager.AllPolicyNames_Faction;
			}
		}

		// Token: 0x06002D54 RID: 11604 RVA: 0x000F8A34 File Offset: 0x000F6C34
		public override void OnGoalComplete()
		{
			base.OnGoalComplete();
			int num = 20 - this.faction.AllCaptureNationGoals(true).Count<TIFactionGoalState>();
			if (num > 0)
			{
				foreach (TINationState tinationState in from x in base.nation.AdjacentNations(false)
					orderby x.numControlPoints_unclamped descending
					select x)
				{
					if (tinationState.executiveFaction == null && this.faction.GoalsWithTarget(tinationState, TIFactionGoalState.CaptureNationGoals, true).Count == 0)
					{
						this.faction.AddGoal(new FactionGoal_CaptureNation_Clean(this.faction, tinationState.numControlPoints_unclamped * 2 - 1, tinationState, this.faction.AI_GetPreferredManagementGoalForNation(tinationState), null), HandleDuplicateGoalRule.ResetImportanceIfHigher, null);
						num--;
						if (num <= 0)
						{
							break;
						}
					}
				}
			}
		}
	}
}
