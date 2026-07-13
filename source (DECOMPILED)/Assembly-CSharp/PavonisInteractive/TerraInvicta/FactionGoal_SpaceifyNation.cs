using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200072A RID: 1834
	public class FactionGoal_SpaceifyNation : FactionGoal_Nation
	{
		// Token: 0x06002DED RID: 11757 RVA: 0x000FA715 File Offset: 0x000F8915
		public FactionGoal_SpaceifyNation()
		{
		}

		// Token: 0x06002DEE RID: 11758 RVA: 0x000FA71D File Offset: 0x000F891D
		public FactionGoal_SpaceifyNation(TIFactionState faction, int importance, TINationState nation)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.nation = nation;
		}

		// Token: 0x06002DEF RID: 11759 RVA: 0x000FA73A File Offset: 0x000F893A
		public static FactionGoal_SpaceifyNation CreateGoal(FactionGoal_SpaceifyNation p)
		{
			FactionGoal_SpaceifyNation factionGoal_SpaceifyNation = GameStateManager.CreateNewGameState<FactionGoal_SpaceifyNation>();
			factionGoal_SpaceifyNation.nation = p.nation;
			return factionGoal_SpaceifyNation;
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x000FA74D File Offset: 0x000F894D
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_SpaceifyNation>(base.ID, false);
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x000FA75C File Offset: 0x000F895C
		public override bool NationMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x000FA75F File Offset: 0x000F895F
		public override bool NationPrioritiesGoal()
		{
			return true;
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x000FA762 File Offset: 0x000F8962
		public override GoalType GetGoalType()
		{
			return GoalType.SpaceifyNation;
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x000FA766 File Offset: 0x000F8966
		public override TIGameState actor()
		{
			if (!(base.nation.executiveFaction == this.faction))
			{
				return this.faction.ref_gameState;
			}
			return base.nation.ref_gameState;
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x000FA797 File Offset: 0x000F8997
		public override TIGameState target()
		{
			return base.nation;
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x000FA79F File Offset: 0x000F899F
		public override TIGameState location()
		{
			return base.nation.capital;
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x000FA7AC File Offset: 0x000F89AC
		public override TIGameState goalProduct()
		{
			return base.nation;
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x000FA7B4 File Offset: 0x000F89B4
		public override bool ValidNewGoal()
		{
			return !this.ShouldDiscardGoal() && !this.GoalFulfilled();
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x000FA7C9 File Offset: 0x000F89C9
		public override bool InProgress()
		{
			return true;
		}

		// Token: 0x06002DFA RID: 11770 RVA: 0x000FA7CC File Offset: 0x000F89CC
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.nation == null || !base.nation.extant || !base.nation.FactionsWithControlPoint.Contains(this.faction);
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x000FA818 File Offset: 0x000F8A18
		public override bool GoalFulfilled()
		{
			return false;
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06002DFC RID: 11772 RVA: 0x000FA81B File Offset: 0x000F8A1B
		public override List<Type> armyOperations
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06002DFD RID: 11773 RVA: 0x000FA81E File Offset: 0x000F8A1E
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_SpaceifyNation.missionModifiers;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06002DFE RID: 11774 RVA: 0x000FA825 File Offset: 0x000F8A25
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

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06002DFF RID: 11775 RVA: 0x000FA84C File Offset: 0x000F8A4C
		public override List<PolicyType> factionLevelPoliciesAtTarget
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06002E00 RID: 11776 RVA: 0x000FA853 File Offset: 0x000F8A53
		public override List<PolicyType> policiesAtTarget
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_SetPolicy;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06002E01 RID: 11777 RVA: 0x000FA85A File Offset: 0x000F8A5A
		public override List<PolicyType> factionLevelPoliciesAsNation
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06002E02 RID: 11778 RVA: 0x000FA861 File Offset: 0x000F8A61
		public override Dictionary<PriorityType, int> prioritiesAsNation
		{
			get
			{
				return FactionGoal_SpaceifyNation.prioritySettings;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06002E03 RID: 11779 RVA: 0x000FA868 File Offset: 0x000F8A68
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_SpaceifyNation.incompatibleGoalsForTarget;
			}
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x000FA86F File Offset: 0x000F8A6F
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x04002191 RID: 8593
		private static readonly Dictionary<string, float> missionModifiers = new Dictionary<string, float>
		{
			{ "Coup", 0f },
			{ "Advise", 5f },
			{ "Crackdown", 10f },
			{ "DefendInterests", 50f },
			{ "GainInfluence", 10f },
			{ "Propaganda", 5f },
			{ "Purge", 10f },
			{ "Unrest", 0f },
			{ "SabotageFacilities", 0f },
			{ "Protect", 2f },
			{ "Stabilize", 10f }
		};

		// Token: 0x04002192 RID: 8594
		private static readonly Dictionary<PriorityType, int> prioritySettings = new Dictionary<PriorityType, int>
		{
			{
				PriorityType.Economy,
				2
			},
			{
				PriorityType.Government,
				1
			},
			{
				PriorityType.Civilian_InitiateSpaceflightProgram,
				3
			},
			{
				PriorityType.LaunchFacilities,
				3
			},
			{
				PriorityType.MissionControl,
				3
			},
			{
				PriorityType.Military_BuildSpaceDefenses,
				1
			},
			{
				PriorityType.Military_BuildSTOSquadron,
				1
			}
		};

		// Token: 0x04002193 RID: 8595
		private static readonly List<GoalType> incompatibleGoalsForTarget = new List<GoalType>
		{
			GoalType.NeutralizeNation,
			GoalType.PillageNation,
			GoalType.ExpandNation,
			GoalType.MilitarizeNation,
			GoalType.DevelopNation
		};
	}
}
