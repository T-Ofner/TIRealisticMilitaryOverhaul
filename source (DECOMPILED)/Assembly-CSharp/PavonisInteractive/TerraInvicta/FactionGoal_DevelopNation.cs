using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000727 RID: 1831
	public class FactionGoal_DevelopNation : FactionGoal_Nation
	{
		// Token: 0x06002DA3 RID: 11683 RVA: 0x000F9F49 File Offset: 0x000F8149
		public FactionGoal_DevelopNation()
		{
		}

		// Token: 0x06002DA4 RID: 11684 RVA: 0x000F9F51 File Offset: 0x000F8151
		public FactionGoal_DevelopNation(TIFactionState faction, int importance, TINationState nation)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.nation = nation;
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x000F9F6E File Offset: 0x000F816E
		public static FactionGoal_DevelopNation CreateGoal(FactionGoal_DevelopNation p)
		{
			FactionGoal_DevelopNation factionGoal_DevelopNation = GameStateManager.CreateNewGameState<FactionGoal_DevelopNation>();
			factionGoal_DevelopNation.nation = p.nation;
			return factionGoal_DevelopNation;
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x000F9F81 File Offset: 0x000F8181
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_DevelopNation>(base.ID, false);
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x000F9F90 File Offset: 0x000F8190
		public override bool NationMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x000F9F93 File Offset: 0x000F8193
		public override bool NationPrioritiesGoal()
		{
			return true;
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x000F9F96 File Offset: 0x000F8196
		public override GoalType GetGoalType()
		{
			return GoalType.DevelopNation;
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x000F9F9A File Offset: 0x000F819A
		public override TIGameState actor()
		{
			if (!(base.nation.executiveFaction == this.faction))
			{
				return this.faction.ref_gameState;
			}
			return base.nation.ref_gameState;
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x000F9FCB File Offset: 0x000F81CB
		public override TIGameState target()
		{
			return base.nation;
		}

		// Token: 0x06002DAC RID: 11692 RVA: 0x000F9FD3 File Offset: 0x000F81D3
		public override TIGameState location()
		{
			return base.nation.capital;
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x000F9FE0 File Offset: 0x000F81E0
		public override TIGameState goalProduct()
		{
			return base.nation;
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x000F9FE8 File Offset: 0x000F81E8
		public override bool ValidNewGoal()
		{
			return !this.ShouldDiscardGoal() && !this.GoalFulfilled();
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x000F9FFD File Offset: 0x000F81FD
		public override bool InProgress()
		{
			return true;
		}

		// Token: 0x06002DB0 RID: 11696 RVA: 0x000FA000 File Offset: 0x000F8200
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.nation == null || !base.nation.extant || !base.nation.FactionsWithControlPoint.Contains(this.faction);
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x000FA04C File Offset: 0x000F824C
		public override bool GoalFulfilled()
		{
			return false;
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06002DB2 RID: 11698 RVA: 0x000FA04F File Offset: 0x000F824F
		public override List<Type> armyOperations
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06002DB3 RID: 11699 RVA: 0x000FA052 File Offset: 0x000F8252
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_DevelopNation.missionModifiers;
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06002DB4 RID: 11700 RVA: 0x000FA059 File Offset: 0x000F8259
		public override List<PolicyType> policiesAsNation
		{
			get
			{
				if (!base.nation.civilWar || !base.nation.cohesionWarning)
				{
					return PolicyManager.RegularPolicyNames_SetPolicy;
				}
				return PolicyManager.StabilizeNationPolicyNames_SetPolicy;
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06002DB5 RID: 11701 RVA: 0x000FA080 File Offset: 0x000F8280
		public override List<PolicyType> factionLevelPoliciesAtTarget
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06002DB6 RID: 11702 RVA: 0x000FA087 File Offset: 0x000F8287
		public override List<PolicyType> policiesAtTarget
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_SetPolicy;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06002DB7 RID: 11703 RVA: 0x000FA08E File Offset: 0x000F828E
		public override List<PolicyType> factionLevelPoliciesAsNation
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06002DB8 RID: 11704 RVA: 0x000FA095 File Offset: 0x000F8295
		public override Dictionary<PriorityType, int> prioritiesAsNation
		{
			get
			{
				return FactionGoal_DevelopNation.prioritySettings;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06002DB9 RID: 11705 RVA: 0x000FA09C File Offset: 0x000F829C
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_DevelopNation.incompatibleGoalsForTarget;
			}
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x000FA0A3 File Offset: 0x000F82A3
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x04002189 RID: 8585
		private static readonly Dictionary<string, float> missionModifiers = new Dictionary<string, float>
		{
			{ "Coup", 0f },
			{ "Advise", 5f },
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

		// Token: 0x0400218A RID: 8586
		private static readonly Dictionary<PriorityType, int> prioritySettings = new Dictionary<PriorityType, int>
		{
			{
				PriorityType.Economy,
				3
			},
			{
				PriorityType.Welfare,
				2
			},
			{
				PriorityType.Knowledge,
				3
			},
			{
				PriorityType.Government,
				3
			},
			{
				PriorityType.Environment,
				2
			},
			{
				PriorityType.Spoils,
				0
			}
		};

		// Token: 0x0400218B RID: 8587
		private static readonly List<GoalType> incompatibleGoalsForTarget = new List<GoalType>
		{
			GoalType.NeutralizeNation,
			GoalType.PillageNation,
			GoalType.ExpandNation,
			GoalType.MilitarizeNation,
			GoalType.SpaceifyNation
		};
	}
}
