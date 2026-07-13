using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000729 RID: 1833
	public class FactionGoal_SupportNation : FactionGoal_Nation
	{
		// Token: 0x06002DD5 RID: 11733 RVA: 0x000FA4A9 File Offset: 0x000F86A9
		public FactionGoal_SupportNation()
		{
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x000FA4B1 File Offset: 0x000F86B1
		public FactionGoal_SupportNation(TIFactionState faction, int importance, TINationState nation)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.nation = nation;
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x000FA4CE File Offset: 0x000F86CE
		public static FactionGoal_SupportNation CreateGoal(FactionGoal_SupportNation p)
		{
			FactionGoal_SupportNation factionGoal_SupportNation = GameStateManager.CreateNewGameState<FactionGoal_SupportNation>();
			factionGoal_SupportNation.nation = p.nation;
			return factionGoal_SupportNation;
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x000FA4E1 File Offset: 0x000F86E1
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_SupportNation>(base.ID, false);
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x000FA4F0 File Offset: 0x000F86F0
		public override bool NationMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x000FA4F3 File Offset: 0x000F86F3
		public override bool PoliciesAsNationGoal()
		{
			return false;
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x000FA4F6 File Offset: 0x000F86F6
		public override bool NationPrioritiesGoal()
		{
			return false;
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x000FA4F9 File Offset: 0x000F86F9
		public override GoalType GetGoalType()
		{
			return GoalType.SupportNation;
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000FA4FD File Offset: 0x000F86FD
		public override TIGameState actor()
		{
			return this.faction.ref_gameState;
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x000FA50A File Offset: 0x000F870A
		public override TIGameState target()
		{
			return base.nation;
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x000FA512 File Offset: 0x000F8712
		public override TIGameState location()
		{
			return base.nation.capital;
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x000FA51F File Offset: 0x000F871F
		public override TIGameState goalProduct()
		{
			return base.nation;
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x000FA527 File Offset: 0x000F8727
		public override bool ValidNewGoal()
		{
			return !this.ShouldDiscardGoal() && !this.GoalFulfilled();
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x000FA53C File Offset: 0x000F873C
		public override bool InProgress()
		{
			return base.nation.extant;
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x000FA549 File Offset: 0x000F8749
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.nation == null || !base.nation.extant || base.nation.executiveFaction == this.faction;
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x000FA587 File Offset: 0x000F8787
		public override bool GoalFulfilled()
		{
			return false;
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06002DE5 RID: 11749 RVA: 0x000FA58A File Offset: 0x000F878A
		public override List<Type> armyOperations
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06002DE6 RID: 11750 RVA: 0x000FA58D File Offset: 0x000F878D
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_SupportNation.missionModifiers;
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06002DE7 RID: 11751 RVA: 0x000FA594 File Offset: 0x000F8794
		public override List<PolicyType> policiesAtTarget
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_SetPolicy;
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06002DE8 RID: 11752 RVA: 0x000FA59B File Offset: 0x000F879B
		public override List<PolicyType> factionLevelPoliciesAtTarget
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06002DE9 RID: 11753 RVA: 0x000FA5A2 File Offset: 0x000F87A2
		public override Dictionary<PriorityType, int> prioritiesAsNation
		{
			get
			{
				return new Dictionary<PriorityType, int>();
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06002DEA RID: 11754 RVA: 0x000FA5A9 File Offset: 0x000F87A9
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_SupportNation.incompatibleGoalsForTarget;
			}
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x000FA5B0 File Offset: 0x000F87B0
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x0400218F RID: 8591
		private static readonly Dictionary<string, float> missionModifiers = new Dictionary<string, float>
		{
			{ "Coup", 0f },
			{ "Advise", 5f },
			{ "Crackdown", 0f },
			{ "DefendInterests", 0f },
			{ "GainInfluence", 0f },
			{ "EnthrallElites", 0f },
			{ "EnthrallPublic", 0f },
			{ "EnthrallUnalignedElites", 0f },
			{ "Propaganda", 0f },
			{ "Purge", 0f },
			{ "Unrest", 0f },
			{ "SabotageFacilities", 0f },
			{ "TerrorizeRegion", 0f },
			{ "Stabilize", 10f },
			{ "BuildFacility", 10f },
			{ "AssumeControl", 10f }
		};

		// Token: 0x04002190 RID: 8592
		private static readonly List<GoalType> incompatibleGoalsForTarget = new List<GoalType>
		{
			GoalType.NeutralizeNation,
			GoalType.PillageNation,
			GoalType.ExpandNation,
			GoalType.DevelopNation,
			GoalType.SpaceifyNation,
			GoalType.CaptureNationClean,
			GoalType.CaptureNationDirty,
			GoalType.MilitarizeNation
		};
	}
}
