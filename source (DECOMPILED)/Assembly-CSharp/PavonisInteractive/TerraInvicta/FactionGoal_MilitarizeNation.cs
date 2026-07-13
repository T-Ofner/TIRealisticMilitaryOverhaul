using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000728 RID: 1832
	public class FactionGoal_MilitarizeNation : FactionGoal_Nation
	{
		// Token: 0x06002DBC RID: 11708 RVA: 0x000FA20B File Offset: 0x000F840B
		public FactionGoal_MilitarizeNation()
		{
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x000FA213 File Offset: 0x000F8413
		public FactionGoal_MilitarizeNation(TIFactionState faction, int importance, TINationState nation)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.nation = nation;
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x000FA230 File Offset: 0x000F8430
		public static FactionGoal_MilitarizeNation CreateGoal(FactionGoal_MilitarizeNation p)
		{
			FactionGoal_MilitarizeNation factionGoal_MilitarizeNation = GameStateManager.CreateNewGameState<FactionGoal_MilitarizeNation>();
			factionGoal_MilitarizeNation.nation = p.nation;
			return factionGoal_MilitarizeNation;
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x000FA243 File Offset: 0x000F8443
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_MilitarizeNation>(base.ID, false);
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x000FA252 File Offset: 0x000F8452
		public override bool NationMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x000FA255 File Offset: 0x000F8455
		public override bool NationPrioritiesGoal()
		{
			return true;
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x000FA258 File Offset: 0x000F8458
		public override GoalType GetGoalType()
		{
			return GoalType.MilitarizeNation;
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x000FA25C File Offset: 0x000F845C
		public override TIGameState actor()
		{
			if (!(base.nation.executiveFaction == this.faction))
			{
				return this.faction.ref_gameState;
			}
			return base.nation.ref_gameState;
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x000FA28D File Offset: 0x000F848D
		public override TIGameState target()
		{
			return base.nation;
		}

		// Token: 0x06002DC5 RID: 11717 RVA: 0x000FA295 File Offset: 0x000F8495
		public override TIGameState location()
		{
			return base.nation.capital;
		}

		// Token: 0x06002DC6 RID: 11718 RVA: 0x000FA2A2 File Offset: 0x000F84A2
		public override TIGameState goalProduct()
		{
			return base.nation;
		}

		// Token: 0x06002DC7 RID: 11719 RVA: 0x000FA2AA File Offset: 0x000F84AA
		public override bool ValidNewGoal()
		{
			return !this.ShouldDiscardGoal();
		}

		// Token: 0x06002DC8 RID: 11720 RVA: 0x000FA2B5 File Offset: 0x000F84B5
		public override bool InProgress()
		{
			return true;
		}

		// Token: 0x06002DC9 RID: 11721 RVA: 0x000FA2B8 File Offset: 0x000F84B8
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.nation == null || !base.nation.extant || !base.nation.FactionsWithControlPoint.Contains(this.faction);
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x000FA304 File Offset: 0x000F8504
		public override bool GoalFulfilled()
		{
			return false;
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06002DCB RID: 11723 RVA: 0x000FA307 File Offset: 0x000F8507
		public override List<Type> armyOperations
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06002DCC RID: 11724 RVA: 0x000FA30A File Offset: 0x000F850A
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_MilitarizeNation.missionModifiers;
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06002DCD RID: 11725 RVA: 0x000FA311 File Offset: 0x000F8511
		public override List<PolicyType> policiesAsNation
		{
			get
			{
				return PolicyManager.RegularPolicyNames_SetPolicy;
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06002DCE RID: 11726 RVA: 0x000FA318 File Offset: 0x000F8518
		public override List<PolicyType> factionLevelPoliciesAtTarget
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06002DCF RID: 11727 RVA: 0x000FA31F File Offset: 0x000F851F
		public override List<PolicyType> policiesAtTarget
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_SetPolicy;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06002DD0 RID: 11728 RVA: 0x000FA326 File Offset: 0x000F8526
		public override List<PolicyType> factionLevelPoliciesAsNation
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x000FA32D File Offset: 0x000F852D
		public override Dictionary<PriorityType, int> prioritiesAsNation
		{
			get
			{
				return FactionGoal_MilitarizeNation.prioritySettings;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06002DD2 RID: 11730 RVA: 0x000FA334 File Offset: 0x000F8534
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_MilitarizeNation.incompatibleGoalsForTarget;
			}
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x000FA33B File Offset: 0x000F853B
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x0400218C RID: 8588
		private static readonly Dictionary<string, float> missionModifiers = new Dictionary<string, float>
		{
			{ "Coup", 0f },
			{ "Advise", 10f },
			{ "Crackdown", 10f },
			{ "DefendInterests", 50f },
			{ "GainInfluence", 10f },
			{ "EnthrallElites", 10f },
			{ "EnthrallPublic", 5f },
			{ "EnthrallUnalignedElites", 10f },
			{ "Propaganda", 5f },
			{ "Purge", 10f },
			{ "Unrest", 0f },
			{ "SabotageFacilities", 0f },
			{ "TerrorizeRegion", 0f },
			{ "Stabilize", 10f }
		};

		// Token: 0x0400218D RID: 8589
		private static readonly Dictionary<PriorityType, int> prioritySettings = new Dictionary<PriorityType, int>
		{
			{
				PriorityType.Military_BuildArmy,
				3
			},
			{
				PriorityType.Military_BuildNuclearWeapons,
				3
			},
			{
				PriorityType.Military_BuildSpaceDefenses,
				3
			},
			{
				PriorityType.Military_InitiateNuclearProgram,
				3
			},
			{
				PriorityType.Military_BuildNavy,
				3
			},
			{
				PriorityType.Military_BuildSTOSquadron,
				3
			}
		};

		// Token: 0x0400218E RID: 8590
		private static readonly List<GoalType> incompatibleGoalsForTarget = new List<GoalType>
		{
			GoalType.NeutralizeNation,
			GoalType.PillageNation,
			GoalType.ExpandNation,
			GoalType.DevelopNation,
			GoalType.SpaceifyNation
		};
	}
}
