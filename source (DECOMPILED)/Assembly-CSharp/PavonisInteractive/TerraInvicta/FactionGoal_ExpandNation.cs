using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000726 RID: 1830
	public class FactionGoal_ExpandNation : FactionGoal_Nation
	{
		// Token: 0x06002D8A RID: 11658 RVA: 0x000F9BFE File Offset: 0x000F7DFE
		public FactionGoal_ExpandNation()
		{
		}

		// Token: 0x06002D8B RID: 11659 RVA: 0x000F9C06 File Offset: 0x000F7E06
		public FactionGoal_ExpandNation(TIFactionState faction, int importance, TINationState nation)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.nation = nation;
		}

		// Token: 0x06002D8C RID: 11660 RVA: 0x000F9C23 File Offset: 0x000F7E23
		public static FactionGoal_ExpandNation CreateGoal(FactionGoal_ExpandNation prospectiveGoal)
		{
			FactionGoal_ExpandNation factionGoal_ExpandNation = GameStateManager.CreateNewGameState<FactionGoal_ExpandNation>();
			factionGoal_ExpandNation.nation = prospectiveGoal.nation;
			return factionGoal_ExpandNation;
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x000F9C36 File Offset: 0x000F7E36
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_ExpandNation>(base.ID, false);
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x000F9C45 File Offset: 0x000F7E45
		public override bool NationMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x000F9C48 File Offset: 0x000F7E48
		public override bool NationPrioritiesGoal()
		{
			return true;
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x000F9C4B File Offset: 0x000F7E4B
		public override GoalType GetGoalType()
		{
			return GoalType.ExpandNation;
		}

		// Token: 0x06002D91 RID: 11665 RVA: 0x000F9C4F File Offset: 0x000F7E4F
		public override TIGameState actor()
		{
			if (!(base.nation.executiveFaction == this.faction))
			{
				return this.faction.ref_gameState;
			}
			return base.nation.ref_gameState;
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x000F9C80 File Offset: 0x000F7E80
		public override TIGameState target()
		{
			return base.nation;
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x000F9C88 File Offset: 0x000F7E88
		public override TIGameState location()
		{
			return base.nation.capital;
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x000F9C95 File Offset: 0x000F7E95
		public override TIGameState goalProduct()
		{
			return base.nation;
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x000F9C9D File Offset: 0x000F7E9D
		public override bool ValidNewGoal()
		{
			return !this.ShouldDiscardGoal() && !this.GoalFulfilled();
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x000F9CB2 File Offset: 0x000F7EB2
		public override bool InProgress()
		{
			return true;
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x000F9CB8 File Offset: 0x000F7EB8
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.nation == null || !base.nation.extant || !base.nation.FactionsWithControlPoint.Contains(this.faction);
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x000F9D04 File Offset: 0x000F7F04
		public override bool GoalFulfilled()
		{
			return false;
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06002D99 RID: 11673 RVA: 0x000F9D07 File Offset: 0x000F7F07
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_ExpandNation.missionModifiers;
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06002D9A RID: 11674 RVA: 0x000F9D0E File Offset: 0x000F7F0E
		public override List<Type> armyOperations
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06002D9B RID: 11675 RVA: 0x000F9D11 File Offset: 0x000F7F11
		public override List<PolicyType> policiesAsNation
		{
			get
			{
				return PolicyManager.RegularPolicyNames_SetPolicy;
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06002D9C RID: 11676 RVA: 0x000F9D18 File Offset: 0x000F7F18
		public override List<PolicyType> factionLevelPoliciesAsNation
		{
			get
			{
				return PolicyManager.AllPolicyNames_Faction;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06002D9D RID: 11677 RVA: 0x000F9D1F File Offset: 0x000F7F1F
		public override List<PolicyType> policiesAtTarget
		{
			get
			{
				return PolicyManager.RegularPolicyNames_SetPolicy;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06002D9E RID: 11678 RVA: 0x000F9D26 File Offset: 0x000F7F26
		public override List<PolicyType> factionLevelPoliciesAtTarget
		{
			get
			{
				return PolicyManager.AllPolicyNames_Faction;
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06002D9F RID: 11679 RVA: 0x000F9D30 File Offset: 0x000F7F30
		public override Dictionary<PriorityType, int> prioritiesAsNation
		{
			get
			{
				if (base.nation.wars.Count <= 0)
				{
					if (!(from x in base.nation.ExternalClaims()
						select x.nation).Intersect<TINationState>(base.nation.rivals).Any<TINationState>())
					{
						return FactionGoal_ExpandNation.prioritySettings_peaceful;
					}
				}
				return FactionGoal_ExpandNation.prioritySettings_war;
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06002DA0 RID: 11680 RVA: 0x000F9DA1 File Offset: 0x000F7FA1
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_ExpandNation.incompatibleGoalsForNation;
			}
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x000F9DA8 File Offset: 0x000F7FA8
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x04002185 RID: 8581
		private static readonly Dictionary<string, float> missionModifiers = new Dictionary<string, float>
		{
			{ "Coup", 0f },
			{ "Advise", 5f },
			{ "Crackdown", 10f },
			{ "DefendInterests", 100f },
			{ "GainInfluence", 10f },
			{ "EnthrallElites", 10f },
			{ "EnthrallPublic", 10f },
			{ "EnthrallUnalignedElites", 10f },
			{ "Propaganda", 5f },
			{ "Purge", 10f },
			{ "Unrest", 0f },
			{ "SabotageFacilities", 0f },
			{ "TerrorizeRegion", 0f },
			{ "Stabilize", 5f }
		};

		// Token: 0x04002186 RID: 8582
		private static readonly Dictionary<PriorityType, int> prioritySettings_war = new Dictionary<PriorityType, int>
		{
			{
				PriorityType.Military_FoundMilitary,
				3
			},
			{
				PriorityType.Military_BuildArmy,
				3
			},
			{
				PriorityType.Military_BuildSpaceDefenses,
				2
			},
			{
				PriorityType.Military_BuildNavy,
				3
			},
			{
				PriorityType.Military,
				3
			}
		};

		// Token: 0x04002187 RID: 8583
		private static readonly Dictionary<PriorityType, int> prioritySettings_peaceful = new Dictionary<PriorityType, int>
		{
			{
				PriorityType.Economy,
				2
			},
			{
				PriorityType.Welfare,
				2
			},
			{
				PriorityType.Knowledge,
				2
			},
			{
				PriorityType.Military_FoundMilitary,
				1
			},
			{
				PriorityType.Military,
				1
			},
			{
				PriorityType.Military_BuildSpaceDefenses,
				1
			}
		};

		// Token: 0x04002188 RID: 8584
		private static readonly List<GoalType> incompatibleGoalsForNation = new List<GoalType>
		{
			GoalType.NeutralizeNation,
			GoalType.PillageNation,
			GoalType.DevelopNation,
			GoalType.MilitarizeNation,
			GoalType.SpaceifyNation
		};
	}
}
