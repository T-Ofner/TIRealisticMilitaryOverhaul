using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000724 RID: 1828
	public class FactionGoal_CaptureNation_Dirty : FactionGoal_CaptureNation
	{
		// Token: 0x06002D62 RID: 11618 RVA: 0x000F8E1F File Offset: 0x000F701F
		public FactionGoal_CaptureNation_Dirty()
		{
		}

		// Token: 0x06002D63 RID: 11619 RVA: 0x000F8E27 File Offset: 0x000F7027
		public FactionGoal_CaptureNation_Dirty(TIFactionState faction, int importance, TINationState nation, GoalType manageNationGoal, TIObjectiveTemplate objective = null)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.nation = nation;
			this.objective = objective;
			this.subsequentGoals = new List<GoalType> { manageNationGoal };
		}

		// Token: 0x06002D64 RID: 11620 RVA: 0x000F8E5F File Offset: 0x000F705F
		public static FactionGoal_CaptureNation_Dirty CreateGoal(FactionGoal_CaptureNation_Dirty prospectiveGoal)
		{
			FactionGoal_CaptureNation_Dirty factionGoal_CaptureNation_Dirty = GameStateManager.CreateNewGameState<FactionGoal_CaptureNation_Dirty>();
			factionGoal_CaptureNation_Dirty.nation = prospectiveGoal.nation;
			factionGoal_CaptureNation_Dirty.objective = prospectiveGoal.objective;
			return factionGoal_CaptureNation_Dirty;
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x000F8E7E File Offset: 0x000F707E
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_CaptureNation_Dirty>(base.ID, false);
		}

		// Token: 0x06002D66 RID: 11622 RVA: 0x000F8E8D File Offset: 0x000F708D
		public override GoalType GetGoalType()
		{
			return GoalType.CaptureNationDirty;
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06002D67 RID: 11623 RVA: 0x000F8E91 File Offset: 0x000F7091
		public override List<PolicyType> policiesAtTarget
		{
			get
			{
				return PolicyManager.RegularPolicyNames_SetPolicy;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06002D68 RID: 11624 RVA: 0x000F8E98 File Offset: 0x000F7098
		public override List<PolicyType> factionLevelPoliciesAtTarget
		{
			get
			{
				return PolicyManager.AllPolicyNames_Faction;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06002D69 RID: 11625 RVA: 0x000F8E9F File Offset: 0x000F709F
		public override Dictionary<PriorityType, int> prioritiesAsNation
		{
			get
			{
				return FactionGoal_CaptureNation_Dirty.prioritySettings;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06002D6A RID: 11626 RVA: 0x000F8EA6 File Offset: 0x000F70A6
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_CaptureNation_Dirty.missionModifiers;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06002D6B RID: 11627 RVA: 0x000F8EAD File Offset: 0x000F70AD
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_CaptureNation_Dirty.incompatibleGoalsForTarget;
			}
		}

		// Token: 0x06002D6C RID: 11628 RVA: 0x000F8EB4 File Offset: 0x000F70B4
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			List<TIFactionGoalState> list = new List<TIFactionGoalState>();
			foreach (GoalType goalType in this.subsequentGoals)
			{
				if (goalType != GoalType.ExpandNation)
				{
					if (goalType != GoalType.DevelopNation)
					{
						if (goalType == GoalType.PillageNation)
						{
							list.Add(new FactionGoal_PillageNation(this.faction, base.importance, base.nation));
						}
					}
					else
					{
						list.Add(new FactionGoal_DevelopNation(this.faction, base.importance, base.nation));
					}
				}
				else
				{
					list.Add(new FactionGoal_ExpandNation(this.faction, base.importance, base.nation));
				}
			}
			return list;
		}

		// Token: 0x0400217E RID: 8574
		private static readonly Dictionary<string, float> missionModifiers = new Dictionary<string, float>
		{
			{ "Coup", 10f },
			{ "Crackdown", 10f },
			{ "DefendInterests", 10f },
			{ "GainInfluence", 10f },
			{ "EnthrallElites", 10f },
			{ "EnthrallPublic", 5f },
			{ "EnthrallUnalignedElites", 10f },
			{ "Propaganda", 5f },
			{ "Purge", 10f },
			{ "SabotageFacilities", 0f },
			{ "Unrest", 10f },
			{ "TerrorizeRegion", 10f },
			{ "Stabilize", 0f },
			{ "Advise", 0f },
			{ "BuildFacility", 2f },
			{ "Abductions", 2f },
			{ "Xenoform", 2f }
		};

		// Token: 0x0400217F RID: 8575
		private static readonly Dictionary<PriorityType, int> prioritySettings = new Dictionary<PriorityType, int> { 
		{
			PriorityType.Unity,
			3
		} };

		// Token: 0x04002180 RID: 8576
		private static readonly List<GoalType> incompatibleGoalsForTarget = new List<GoalType>
		{
			GoalType.CaptureNationClean,
			GoalType.SupportNation,
			GoalType.NeutralizeNation
		};
	}
}
