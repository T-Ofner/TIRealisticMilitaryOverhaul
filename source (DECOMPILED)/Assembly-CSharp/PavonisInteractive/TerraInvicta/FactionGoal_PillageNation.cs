using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200072B RID: 1835
	public class FactionGoal_PillageNation : FactionGoal_Nation
	{
		// Token: 0x06002E06 RID: 11782 RVA: 0x000FA9B4 File Offset: 0x000F8BB4
		public FactionGoal_PillageNation()
		{
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x000FA9BC File Offset: 0x000F8BBC
		public FactionGoal_PillageNation(TIFactionState faction, int importance, TINationState nation)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.nation = nation;
		}

		// Token: 0x06002E08 RID: 11784 RVA: 0x000FA9D9 File Offset: 0x000F8BD9
		public static FactionGoal_PillageNation CreateGoal(FactionGoal_PillageNation p)
		{
			FactionGoal_PillageNation factionGoal_PillageNation = GameStateManager.CreateNewGameState<FactionGoal_PillageNation>();
			factionGoal_PillageNation.nation = p.nation;
			return factionGoal_PillageNation;
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x000FA9EC File Offset: 0x000F8BEC
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_PillageNation>(base.ID, false);
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x000FA9FB File Offset: 0x000F8BFB
		public override bool NationMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x000FA9FE File Offset: 0x000F8BFE
		public override bool NationPrioritiesGoal()
		{
			return true;
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x000FAA01 File Offset: 0x000F8C01
		public override GoalType GetGoalType()
		{
			return GoalType.PillageNation;
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x000FAA05 File Offset: 0x000F8C05
		public override TIGameState actor()
		{
			if (!(base.nation.executiveFaction == this.faction))
			{
				return this.faction.ref_gameState;
			}
			return base.nation.ref_gameState;
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x000FAA36 File Offset: 0x000F8C36
		public override TIGameState target()
		{
			return base.nation;
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x000FAA3E File Offset: 0x000F8C3E
		public override TIGameState location()
		{
			return base.nation.capital;
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x000FAA4B File Offset: 0x000F8C4B
		public override TIGameState goalProduct()
		{
			return base.nation;
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x000FAA53 File Offset: 0x000F8C53
		public override bool ValidNewGoal()
		{
			return !this.ShouldDiscardGoal() && !this.GoalFulfilled();
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x000FAA68 File Offset: 0x000F8C68
		public override bool InProgress()
		{
			return true;
		}

		// Token: 0x06002E13 RID: 11795 RVA: 0x000FAA6C File Offset: 0x000F8C6C
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.nation == null || !base.nation.extant || !base.nation.FactionsWithControlPoint.Contains(this.faction);
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x000FAAB8 File Offset: 0x000F8CB8
		public override bool GoalFulfilled()
		{
			return false;
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06002E15 RID: 11797 RVA: 0x000FAABB File Offset: 0x000F8CBB
		public override List<PolicyType> policiesAsNation
		{
			get
			{
				return FactionGoal_PillageNation.executivepolicies_SetPolicy;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06002E16 RID: 11798 RVA: 0x000FAAC2 File Offset: 0x000F8CC2
		public override List<PolicyType> factionLevelPoliciesAsNation
		{
			get
			{
				return PolicyManager.DegradeRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06002E17 RID: 11799 RVA: 0x000FAAC9 File Offset: 0x000F8CC9
		public override List<PolicyType> policiesAtTarget
		{
			get
			{
				return new List<PolicyType>();
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06002E18 RID: 11800 RVA: 0x000FAAD0 File Offset: 0x000F8CD0
		public override List<PolicyType> factionLevelPoliciesAtTarget
		{
			get
			{
				return PolicyManager.DegradeRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06002E19 RID: 11801 RVA: 0x000FAAD7 File Offset: 0x000F8CD7
		public override List<Type> armyOperations
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x000FAADA File Offset: 0x000F8CDA
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_PillageNation.missionModifiers;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06002E1B RID: 11803 RVA: 0x000FAAE1 File Offset: 0x000F8CE1
		public override Dictionary<PriorityType, int> prioritiesAsNation
		{
			get
			{
				return FactionGoal_PillageNation.prioritySettings;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06002E1C RID: 11804 RVA: 0x000FAAE8 File Offset: 0x000F8CE8
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_PillageNation.incompatibleGoalsForTarget;
			}
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x000FAAEF File Offset: 0x000F8CEF
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x04002194 RID: 8596
		private static readonly Dictionary<string, float> missionModifiers = new Dictionary<string, float>
		{
			{ "Advise", 0f },
			{ "DefendInterests", 0f },
			{ "Stabilize", 0f }
		};

		// Token: 0x04002195 RID: 8597
		private static readonly List<PolicyType> executivepolicies_SetPolicy = new List<PolicyType>
		{
			PolicyType.PeacefulBreakupOption,
			PolicyType.TransferRegionsOption
		};

		// Token: 0x04002196 RID: 8598
		private static readonly Dictionary<PriorityType, int> prioritySettings = new Dictionary<PriorityType, int>
		{
			{
				PriorityType.Economy,
				0
			},
			{
				PriorityType.Welfare,
				0
			},
			{
				PriorityType.Military_BuildArmy,
				0
			},
			{
				PriorityType.Military_BuildNuclearWeapons,
				0
			},
			{
				PriorityType.Military_BuildSpaceDefenses,
				0
			},
			{
				PriorityType.Military_InitiateNuclearProgram,
				0
			},
			{
				PriorityType.Knowledge,
				0
			},
			{
				PriorityType.LaunchFacilities,
				0
			},
			{
				PriorityType.Military,
				0
			},
			{
				PriorityType.MissionControl,
				0
			},
			{
				PriorityType.Funding,
				0
			},
			{
				PriorityType.Civilian_InitiateSpaceflightProgram,
				0
			},
			{
				PriorityType.Spoils,
				3
			},
			{
				PriorityType.Unity,
				0
			},
			{
				PriorityType.Military_BuildNavy,
				0
			}
		};

		// Token: 0x04002197 RID: 8599
		private static readonly List<GoalType> incompatibleGoalsForTarget = new List<GoalType>
		{
			GoalType.NeutralizeNation,
			GoalType.DevelopNation,
			GoalType.ExpandNation,
			GoalType.MilitarizeNation,
			GoalType.SpaceifyNation
		};
	}
}
