using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Actions;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000730 RID: 1840
	public class FactionGoal_NonAggressionPact : FactionGoal_FriendlyRelations
	{
		// Token: 0x06002E5F RID: 11871 RVA: 0x000FC111 File Offset: 0x000FA311
		public FactionGoal_NonAggressionPact()
		{
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x000FC119 File Offset: 0x000FA319
		public FactionGoal_NonAggressionPact(TIFactionState faction, int importance, TIFactionState enemyFaction)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.targetFaction = enemyFaction;
		}

		// Token: 0x06002E61 RID: 11873 RVA: 0x000FC138 File Offset: 0x000FA338
		public static FactionGoal_NonAggressionPact CreateGoal(FactionGoal_NonAggressionPact p)
		{
			FactionGoal_NonAggressionPact factionGoal_NonAggressionPact = GameStateManager.CreateNewGameState<FactionGoal_NonAggressionPact>();
			factionGoal_NonAggressionPact.faction = p.faction;
			factionGoal_NonAggressionPact.targetFaction = p.targetFaction;
			factionGoal_NonAggressionPact.yesterdaysHate = factionGoal_NonAggressionPact.faction.GetFactionHate(factionGoal_NonAggressionPact.targetFaction);
			return factionGoal_NonAggressionPact;
		}

		// Token: 0x06002E62 RID: 11874 RVA: 0x000FC17B File Offset: 0x000FA37B
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_NonAggressionPact>(base.ID, false);
		}

		// Token: 0x06002E63 RID: 11875 RVA: 0x000FC18A File Offset: 0x000FA38A
		public override bool NationMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x000FC18D File Offset: 0x000FA38D
		public override bool FactionMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002E65 RID: 11877 RVA: 0x000FC190 File Offset: 0x000FA390
		public override bool PoliciesAtTargetNationGoal()
		{
			return true;
		}

		// Token: 0x06002E66 RID: 11878 RVA: 0x000FC193 File Offset: 0x000FA393
		public override GoalType GetGoalType()
		{
			return GoalType.NonAggressionPact;
		}

		// Token: 0x06002E67 RID: 11879 RVA: 0x000FC197 File Offset: 0x000FA397
		public override TIGameState actor()
		{
			return this.faction;
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x000FC19F File Offset: 0x000FA39F
		public override TIGameState target()
		{
			return base.targetFaction;
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x000FC1A7 File Offset: 0x000FA3A7
		public override TIGameState location()
		{
			return null;
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x000FC1AA File Offset: 0x000FA3AA
		public override TIGameState goalProduct()
		{
			return base.targetFaction;
		}

		// Token: 0x06002E6B RID: 11883 RVA: 0x000FC1B2 File Offset: 0x000FA3B2
		public override bool ValidNewGoal()
		{
			return base.importance > 0 && !(base.targetFaction == null) && !this.GoalFulfilled();
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x000FC1D6 File Offset: 0x000FA3D6
		public override bool InProgress()
		{
			return true;
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x000FC1D9 File Offset: 0x000FA3D9
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.targetFaction == null || AIEvaluators.FactionsGoToWar(this.faction, base.targetFaction);
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x000FC205 File Offset: 0x000FA405
		public override bool GoalFulfilled()
		{
			return !this.faction.permanentAlly(base.targetFaction) && base.targetFaction.GetObjectivesByTypeAndStatus(ObjectiveType.Victory, ObjectiveStatus.Unlocked).Count > 0;
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06002E6F RID: 11887 RVA: 0x000FC231 File Offset: 0x000FA431
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_NonAggressionPact.missionModifiers;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06002E70 RID: 11888 RVA: 0x000FC238 File Offset: 0x000FA438
		public override List<Type> armyOperations
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06002E71 RID: 11889 RVA: 0x000FC23B File Offset: 0x000FA43B
		public override List<PolicyType> policiesAtTarget
		{
			get
			{
				return FactionGoal_NonAggressionPact.policies_SetPolicy;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06002E72 RID: 11890 RVA: 0x000FC242 File Offset: 0x000FA442
		public override List<PolicyType> factionLevelPoliciesAtTarget
		{
			get
			{
				return FactionGoal_NonAggressionPact.policies_faction;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06002E73 RID: 11891 RVA: 0x000FC249 File Offset: 0x000FA449
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_NonAggressionPact.incompatibleGoalsForFaction;
			}
		}

		// Token: 0x06002E74 RID: 11892 RVA: 0x000FC250 File Offset: 0x000FA450
		public override void DailyGoalMaintenance()
		{
			float factionHate = this.faction.GetFactionHate(base.targetFaction);
			if (factionHate > 1f && factionHate > base.yesterdaysHate && (factionHate >= TIGlobalConfig.globalConfig.factionHateWarThreshold || factionHate - base.yesterdaysHate >= 3f || !AIEvaluators.HumanFactionTooBeatDownToContinue(this.faction, base.targetFaction)))
			{
				this.faction.playerControl.StartAction(new BreakPactAction(this.faction, base.targetFaction, new List<TradeOffer.TreatyType> { TradeOffer.TreatyType.NAP }));
			}
			else if (this.faction.player.isAI && (this.faction.currentlyHuntingHydraToKill || this.faction.currentlyCapturingHydra) && base.targetFaction.IsAlienFaction)
			{
				this.faction.playerControl.StartAction(new BreakPactAction(this.faction, base.targetFaction, new List<TradeOffer.TreatyType> { TradeOffer.TreatyType.NAP }));
			}
			else
			{
				List<TIFactionGoalState> list = this.faction.factionGoals[GoalType.AttackWithFleet].Where<TIFactionGoalState>(delegate(TIFactionGoalState x)
				{
					TIGameState tigameState = x.target();
					return ((tigameState != null) ? tigameState.ref_faction : null) == this.target();
				}).ToList<TIFactionGoalState>();
				list.AddRange(this.faction.factionGoals[GoalType.CaptureHab].Where<TIFactionGoalState>(delegate(TIFactionGoalState x)
				{
					TIGameState tigameState2 = x.target();
					return ((tigameState2 != null) ? tigameState2.ref_faction : null) == this.target();
				}).ToList<TIFactionGoalState>());
				list.ForEach(delegate(TIFactionGoalState x)
				{
					x.SetImportance(0);
				});
			}
			if (this.faction.intelSharingFactions.Contains(base.targetFaction) && AIEvaluators.GetWillingnessToShareIntel(this.faction, base.targetFaction, false, true) < 1)
			{
				this.faction.playerControl.StartAction(new BreakPactAction(this.faction, base.targetFaction, new List<TradeOffer.TreatyType> { TradeOffer.TreatyType.Intel }));
			}
			base.yesterdaysHate = factionHate;
		}

		// Token: 0x06002E75 RID: 11893 RVA: 0x000FC428 File Offset: 0x000FA628
		public override void OnGoalComplete()
		{
			base.OnGoalComplete();
			if (this.faction.intelSharingFactions.Contains(base.targetFaction) && AIEvaluators.GetWillingnessToShareIntel(this.faction, base.targetFaction, false, true) < 1)
			{
				this.faction.playerControl.StartAction(new BreakPactAction(this.faction, base.targetFaction, new List<TradeOffer.TreatyType> { TradeOffer.TreatyType.Intel }));
			}
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x000FC496 File Offset: 0x000FA696
		public override void OnGoalRemoved()
		{
			TINotificationQueueState.AddCouncilorMessage(this.faction, CouncilorChatType.NAPEnded, base.targetFaction);
		}

		// Token: 0x040021A4 RID: 8612
		private static readonly Dictionary<string, float> missionModifiers = new Dictionary<string, float>
		{
			{ "Coup", 0f },
			{ "Crackdown", 0f },
			{ "Purge", 0f },
			{ "Unrest", 0f },
			{ "Propaganda", 0.1f },
			{ "SabotageFacilities", 0f },
			{ "Assassinate", 0f },
			{ "Detain", 0f },
			{ "HostileTakeover", 0f },
			{ "SabotageProject", 0f },
			{ "StealProject", 0f },
			{ "Turn", 0f },
			{ "SeizeSpaceAsset", 0f },
			{ "ControlSpaceAsset", 0f },
			{ "SabotageHabModule", 0f },
			{ "EnthrallElites", 0f },
			{ "EnthrallOrg", 0f }
		};

		// Token: 0x040021A5 RID: 8613
		private static readonly List<GoalType> incompatibleGoalsForFaction = new List<GoalType>
		{
			GoalType.WarOnFaction,
			GoalType.TruceWithFaction
		};

		// Token: 0x040021A6 RID: 8614
		private static readonly List<PolicyType> policies_SetPolicy = new List<PolicyType> { PolicyType.EndWarOption };

		// Token: 0x040021A7 RID: 8615
		private static readonly List<PolicyType> policies_faction = new List<PolicyType>
		{
			PolicyType.EndRivalryOption,
			PolicyType.ProposeAllianceOption
		};
	}
}
