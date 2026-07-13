using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Actions;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200072F RID: 1839
	public class FactionGoal_TruceWithFaction : FactionGoal_FriendlyRelations
	{
		// Token: 0x06002E44 RID: 11844 RVA: 0x000FBC70 File Offset: 0x000F9E70
		public FactionGoal_TruceWithFaction()
		{
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x000FBC78 File Offset: 0x000F9E78
		public FactionGoal_TruceWithFaction(TIFactionState faction, int importance, TIFactionState enemyFaction)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.targetFaction = enemyFaction;
			this.expireDate = new TIDateTime(TITimeState.Now());
			this.expireDate.AddMonths(12);
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x000FBCB4 File Offset: 0x000F9EB4
		public static FactionGoal_TruceWithFaction CreateGoal(FactionGoal_TruceWithFaction p)
		{
			FactionGoal_TruceWithFaction factionGoal_TruceWithFaction = GameStateManager.CreateNewGameState<FactionGoal_TruceWithFaction>();
			factionGoal_TruceWithFaction.faction = p.faction;
			factionGoal_TruceWithFaction.targetFaction = p.targetFaction;
			factionGoal_TruceWithFaction.expireDate = new TIDateTime(p.expireDate);
			factionGoal_TruceWithFaction.yesterdaysHate = p.faction.GetFactionHate(factionGoal_TruceWithFaction.targetFaction);
			return factionGoal_TruceWithFaction;
		}

		// Token: 0x06002E47 RID: 11847 RVA: 0x000FBD08 File Offset: 0x000F9F08
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_TruceWithFaction>(base.ID, false);
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x000FBD17 File Offset: 0x000F9F17
		public override bool NationMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x000FBD1A File Offset: 0x000F9F1A
		public override bool FactionMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002E4A RID: 11850 RVA: 0x000FBD1D File Offset: 0x000F9F1D
		public override bool PoliciesAtTargetNationGoal()
		{
			return true;
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x000FBD20 File Offset: 0x000F9F20
		public override GoalType GetGoalType()
		{
			return GoalType.TruceWithFaction;
		}

		// Token: 0x06002E4C RID: 11852 RVA: 0x000FBD24 File Offset: 0x000F9F24
		public override TIGameState actor()
		{
			return this.faction;
		}

		// Token: 0x06002E4D RID: 11853 RVA: 0x000FBD2C File Offset: 0x000F9F2C
		public override TIGameState target()
		{
			return base.targetFaction;
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x000FBD34 File Offset: 0x000F9F34
		public override TIGameState location()
		{
			return null;
		}

		// Token: 0x06002E4F RID: 11855 RVA: 0x000FBD37 File Offset: 0x000F9F37
		public override TIGameState goalProduct()
		{
			return base.targetFaction;
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x000FBD3F File Offset: 0x000F9F3F
		public override bool ValidNewGoal()
		{
			return !this.ShouldDiscardGoal() && !this.GoalFulfilled();
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x000FBD54 File Offset: 0x000F9F54
		public override bool InProgress()
		{
			return true;
		}

		// Token: 0x06002E52 RID: 11858 RVA: 0x000FBD57 File Offset: 0x000F9F57
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.targetFaction == null;
		}

		// Token: 0x06002E53 RID: 11859 RVA: 0x000FBD70 File Offset: 0x000F9F70
		public override bool GoalFulfilled()
		{
			return TITimeState.Now() > this.expireDate;
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06002E54 RID: 11860 RVA: 0x000FBD82 File Offset: 0x000F9F82
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_TruceWithFaction.missionModifiers;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06002E55 RID: 11861 RVA: 0x000FBD89 File Offset: 0x000F9F89
		public override List<Type> armyOperations
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06002E56 RID: 11862 RVA: 0x000FBD8C File Offset: 0x000F9F8C
		public override List<PolicyType> policiesAtTarget
		{
			get
			{
				return FactionGoal_TruceWithFaction.policies_SetPolicy;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06002E57 RID: 11863 RVA: 0x000FBD93 File Offset: 0x000F9F93
		public override List<PolicyType> factionLevelPoliciesAtTarget
		{
			get
			{
				return FactionGoal_TruceWithFaction.policies_faction;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06002E58 RID: 11864 RVA: 0x000FBD9A File Offset: 0x000F9F9A
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_TruceWithFaction.incompatibleGoalsForFaction;
			}
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x000FBDA1 File Offset: 0x000F9FA1
		public override void OnGoalAssigned()
		{
			this.faction.GainFactionHate(base.targetFaction, -3f, false, "New Truce", true);
		}

		// Token: 0x06002E5A RID: 11866 RVA: 0x000FBDC0 File Offset: 0x000F9FC0
		public override void DailyGoalMaintenance()
		{
			float factionHate = this.faction.GetFactionHate(base.targetFaction);
			if (factionHate > base.yesterdaysHate && factionHate > 1f && (factionHate > TIGlobalConfig.globalConfig.factionHateWarThreshold || factionHate - base.yesterdaysHate >= 3f || !AIEvaluators.HumanFactionTooBeatDownToContinue(this.faction, base.targetFaction)))
			{
				this.faction.playerControl.StartAction(new BreakPactAction(this.faction, base.targetFaction, new List<TradeOffer.TreatyType> { TradeOffer.TreatyType.Truce }));
			}
			else if (this.faction.player.isAI && (this.faction.currentlyHuntingHydraToKill || this.faction.currentlyCapturingHydra) && base.targetFaction.IsAlienFaction)
			{
				this.faction.playerControl.StartAction(new BreakPactAction(this.faction, base.targetFaction, new List<TradeOffer.TreatyType> { TradeOffer.TreatyType.Truce }));
			}
			else
			{
				this.faction.GainFactionHate(base.targetFaction, -0.02f, false, "Sustained Truce", true);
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
			base.yesterdaysHate = factionHate;
		}

		// Token: 0x06002E5B RID: 11867 RVA: 0x000FBF5A File Offset: 0x000FA15A
		public override void OnGoalRemoved()
		{
			TINotificationQueueState.AddCouncilorMessage(this.faction, CouncilorChatType.TruceEnded, base.targetFaction);
		}

		// Token: 0x0400219E RID: 8606
		public const int truceDuration_months = 12;

		// Token: 0x0400219F RID: 8607
		public TIDateTime expireDate;

		// Token: 0x040021A0 RID: 8608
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

		// Token: 0x040021A1 RID: 8609
		private static readonly List<GoalType> incompatibleGoalsForFaction = new List<GoalType>
		{
			GoalType.WarOnFaction,
			GoalType.NonAggressionPact
		};

		// Token: 0x040021A2 RID: 8610
		private static readonly List<PolicyType> policies_SetPolicy = new List<PolicyType> { PolicyType.EndWarOption };

		// Token: 0x040021A3 RID: 8611
		private static readonly List<PolicyType> policies_faction = new List<PolicyType> { PolicyType.EndRivalryOption };
	}
}
