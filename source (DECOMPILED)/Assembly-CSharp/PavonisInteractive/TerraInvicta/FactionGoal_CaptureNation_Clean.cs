using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000723 RID: 1827
	public class FactionGoal_CaptureNation_Clean : FactionGoal_CaptureNation
	{
		// Token: 0x06002D56 RID: 11606 RVA: 0x000F8B30 File Offset: 0x000F6D30
		public FactionGoal_CaptureNation_Clean()
		{
		}

		// Token: 0x06002D57 RID: 11607 RVA: 0x000F8B38 File Offset: 0x000F6D38
		public FactionGoal_CaptureNation_Clean(TIFactionState faction, int importance, TINationState nation, GoalType manageNationGoal, TIObjectiveTemplate objective = null)
		{
			this.faction = faction;
			base.nation = nation;
			base.SetImportance(importance);
			this.objective = objective;
			this.subsequentGoals = new List<GoalType> { manageNationGoal };
		}

		// Token: 0x06002D58 RID: 11608 RVA: 0x000F8B70 File Offset: 0x000F6D70
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_CaptureNation_Clean>(base.ID, false);
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x000F8B7F File Offset: 0x000F6D7F
		public static FactionGoal_CaptureNation_Clean CreateGoal(FactionGoal_CaptureNation_Clean prospectiveGoal)
		{
			FactionGoal_CaptureNation_Clean factionGoal_CaptureNation_Clean = GameStateManager.CreateNewGameState<FactionGoal_CaptureNation_Clean>();
			factionGoal_CaptureNation_Clean.nation = prospectiveGoal.nation;
			factionGoal_CaptureNation_Clean.objective = prospectiveGoal.objective;
			return factionGoal_CaptureNation_Clean;
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x000F8B9E File Offset: 0x000F6D9E
		public override GoalType GetGoalType()
		{
			return GoalType.CaptureNationClean;
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06002D5B RID: 11611 RVA: 0x000F8BA2 File Offset: 0x000F6DA2
		public override List<PolicyType> policiesAtTarget
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_SetPolicy;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06002D5C RID: 11612 RVA: 0x000F8BA9 File Offset: 0x000F6DA9
		public override List<PolicyType> factionLevelPoliciesAtTarget
		{
			get
			{
				return PolicyManager.ImproveRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06002D5D RID: 11613 RVA: 0x000F8BB0 File Offset: 0x000F6DB0
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_CaptureNation_Clean.missionModifiers;
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06002D5E RID: 11614 RVA: 0x000F8BB7 File Offset: 0x000F6DB7
		public override Dictionary<PriorityType, int> prioritiesAsNation
		{
			get
			{
				return FactionGoal_CaptureNation_Clean.prioritySettings;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06002D5F RID: 11615 RVA: 0x000F8BBE File Offset: 0x000F6DBE
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_CaptureNation_Clean.incompatibleGoalsForTarget;
			}
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x000F8BC8 File Offset: 0x000F6DC8
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			List<TIFactionGoalState> list = new List<TIFactionGoalState>();
			using (List<GoalType>.Enumerator enumerator = this.subsequentGoals.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					switch (enumerator.Current)
					{
					case GoalType.ExpandNation:
						list.Add(new FactionGoal_ExpandNation(this.faction, base.importance, base.nation));
						break;
					case GoalType.DevelopNation:
						list.Add(new FactionGoal_DevelopNation(this.faction, base.importance, base.nation));
						break;
					case GoalType.MilitarizeNation:
						list.Add(new FactionGoal_MilitarizeNation(this.faction, base.importance, base.nation));
						break;
					case GoalType.PillageNation:
						list.Add(new FactionGoal_PillageNation(this.faction, base.importance, base.nation));
						break;
					case GoalType.SpaceifyNation:
						list.Add(new FactionGoal_SpaceifyNation(this.faction, base.importance, base.nation));
						break;
					}
				}
			}
			return list;
		}

		// Token: 0x0400217B RID: 8571
		private static readonly Dictionary<string, float> missionModifiers = new Dictionary<string, float>
		{
			{ "Coup", 0f },
			{ "Crackdown", 10f },
			{ "GainInfluence", 10f },
			{ "DefendInterests", 10f },
			{ "EnthrallElites", 10f },
			{ "EnthrallPublic", 5f },
			{ "EnthrallUnalignedElites", 10f },
			{ "Propaganda", 5f },
			{ "Purge", 10f },
			{ "SabotageFacilities", 0f },
			{ "Unrest", 0f },
			{ "TerrorizeRegion", 0f },
			{ "BuildFacility", 3f },
			{ "Abductions", 2f },
			{ "Xenoform", 2f }
		};

		// Token: 0x0400217C RID: 8572
		private static readonly Dictionary<PriorityType, int> prioritySettings = new Dictionary<PriorityType, int> { 
		{
			PriorityType.Unity,
			1
		} };

		// Token: 0x0400217D RID: 8573
		private static readonly List<GoalType> incompatibleGoalsForTarget = new List<GoalType>
		{
			GoalType.CaptureNationDirty,
			GoalType.NeutralizeNation,
			GoalType.SupportNation
		};
	}
}
