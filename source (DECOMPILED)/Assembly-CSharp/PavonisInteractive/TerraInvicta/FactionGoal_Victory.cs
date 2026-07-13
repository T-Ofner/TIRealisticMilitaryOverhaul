using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000752 RID: 1874
	public class FactionGoal_Victory : TIFactionGoalState
	{
		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x0600310C RID: 12556 RVA: 0x001079F0 File Offset: 0x00105BF0
		// (set) Token: 0x0600310D RID: 12557 RVA: 0x00107A2E File Offset: 0x00105C2E
		public override TIObjectiveTemplate objective
		{
			get
			{
				if (!string.IsNullOrEmpty(this.victoryObjectiveTemplateName))
				{
					TIObjectiveTemplate tiobjectiveTemplate = TemplateManager.Find<TIObjectiveTemplate>(this.victoryObjectiveTemplateName, false);
					if (tiobjectiveTemplate != null)
					{
						this.objective = tiobjectiveTemplate;
					}
				}
				this.victoryObjectiveTemplateName = null;
				return base.objective;
			}
			set
			{
				base.objective = value;
			}
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x00107A37 File Offset: 0x00105C37
		public FactionGoal_Victory()
		{
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x00107A3F File Offset: 0x00105C3F
		public FactionGoal_Victory(TIFactionState faction, TIVictoryTemplate victoryTemplate, TIObjectiveTemplate victoryObjective)
		{
			this.faction = faction;
			base.SetImportance(20);
			this.victoryTemplateName = victoryTemplate.dataName;
			this.objective = victoryObjective;
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x00107A69 File Offset: 0x00105C69
		public static FactionGoal_Victory CreateGoal(FactionGoal_Victory p)
		{
			FactionGoal_Victory factionGoal_Victory = GameStateManager.CreateNewGameState<FactionGoal_Victory>();
			factionGoal_Victory.victoryTemplateName = p.victoryTemplateName;
			factionGoal_Victory._victoryTemplate = p.victoryTemplate;
			return factionGoal_Victory;
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06003111 RID: 12561 RVA: 0x00107A88 File Offset: 0x00105C88
		public TIVictoryTemplate victoryTemplate
		{
			get
			{
				if (this._victoryTemplate == null)
				{
					this._victoryTemplate = TemplateManager.Find<TIVictoryTemplate>(this.victoryTemplateName, false);
				}
				return this._victoryTemplate;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06003112 RID: 12562 RVA: 0x00107AAA File Offset: 0x00105CAA
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return new List<GoalType>();
			}
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x00107AB1 File Offset: 0x00105CB1
		public override GoalType GetGoalType()
		{
			return GoalType.PursueVictory;
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x00107AB5 File Offset: 0x00105CB5
		public override TIGameState actor()
		{
			return this.faction;
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x00107ABD File Offset: 0x00105CBD
		public override TIGameState target()
		{
			return this.victoryMissionTarget;
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x00107AC5 File Offset: 0x00105CC5
		public override TIGameState location()
		{
			return this.target();
		}

		// Token: 0x06003117 RID: 12567 RVA: 0x00107ACD File Offset: 0x00105CCD
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_Victory>(base.ID, false);
		}

		// Token: 0x06003118 RID: 12568 RVA: 0x00107ADC File Offset: 0x00105CDC
		public override bool ValidNewGoal()
		{
			TIFactionState faction = this.faction;
			return faction != null && faction.unlockedVictoryObjective;
		}

		// Token: 0x06003119 RID: 12569 RVA: 0x00107AEF File Offset: 0x00105CEF
		public override bool IsDuplicate(TIFactionGoalState testGoal, TIGameState testTarget)
		{
			return testGoal.faction.GoalsOfType(GoalType.PursueVictory, false, true).Count > 0;
		}

		// Token: 0x0600311A RID: 12570 RVA: 0x00107B08 File Offset: 0x00105D08
		public override bool InProgress()
		{
			return this.faction.unlockedVictoryObjective;
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x00107B15 File Offset: 0x00105D15
		public override bool ShouldDiscardGoal()
		{
			return false;
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x00107B18 File Offset: 0x00105D18
		public override bool GoalFulfilled()
		{
			return false;
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x00107B1B File Offset: 0x00105D1B
		public override TIGameState goalProduct()
		{
			return null;
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x00107B1E File Offset: 0x00105D1E
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return new List<TIFactionGoalState>();
		}

		// Token: 0x0600311F RID: 12575 RVA: 0x00107B25 File Offset: 0x00105D25
		public override void ChangeTarget(TIGameState newTarget)
		{
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x00107B27 File Offset: 0x00105D27
		public override void DailyGoalMaintenance()
		{
			base.DailyGoalMaintenance();
			this.ManageAttacks();
			this.ManageCouncilorTransport();
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x00107B3C File Offset: 0x00105D3C
		public void ManageCouncilorTransport()
		{
			ValueTuple<TICouncilorState, TIMissionTemplate> valueTuple = this.faction.councilors.Select<TICouncilorState, ValueTuple<TICouncilorState, TIMissionTemplate>>((TICouncilorState x) => new ValueTuple<TICouncilorState, TIMissionTemplate>(x, x.GetPossibleMissionList(false, false, true, null, false).FirstOrDefault<TIMissionTemplate>((TIMissionTemplate y) => y.IsVictoryMission))).FirstOrDefault<ValueTuple<TICouncilorState, TIMissionTemplate>>(([TupleElementNames(new string[] { "Councilor", "Mission" })] ValueTuple<TICouncilorState, TIMissionTemplate> x) => x.Item2 != null);
			TICouncilorState victoryCouncilor = valueTuple.Item1;
			TIMissionTemplate item = valueTuple.Item2;
			bool flag = false;
			if (this.faction.victoryTemplate.AllVictoryConditionsMet(this.faction))
			{
				flag = true;
			}
			if (!flag)
			{
				return;
			}
			if ((from x in this.faction.GoalsOfType(GoalType.TransportCouncilorsViaFleet, false, true)
				select x as FactionGoal_TransportCouncilorsWithFleet).Any<FactionGoal_TransportCouncilorsWithFleet>((FactionGoal_TransportCouncilorsWithFleet x) => x.assignedCouncilors.Contains(victoryCouncilor)))
			{
				return;
			}
			TIMissionTarget_VictoryMissionTarget timissionTarget_VictoryMissionTarget = ((item != null) ? item.target : null) as TIMissionTarget_VictoryMissionTarget;
			if (timissionTarget_VictoryMissionTarget != null)
			{
				TIGameState tigameState = (from x in timissionTarget_VictoryMissionTarget.GetVictoryTargets(this.faction)
					orderby x.ref_spaceBody == victoryCouncilor.ref_spaceBody descending, x.ref_system == victoryCouncilor.ref_system descending, x.ref_orbit == null && x.ref_fleet == null descending
					select x).ThenByDescending<TIGameState, bool>(delegate(TIGameState x)
				{
					TIFactionState ref_faction = x.ref_faction;
					return ref_faction != null && ref_faction.permanentAlly(this.faction);
				}).ThenByDescending<TIGameState, bool>(delegate(TIGameState x)
				{
					TIHabState ref_hab = x.ref_hab;
					return ref_hab != null && ref_hab.IsStation;
				}).ThenByDescending<TIGameState, float>(delegate(TIGameState x)
				{
					if (x.ref_hab == null)
					{
						return 0f;
					}
					float num = (x.ref_hab.IsStation ? x.ref_hab.AggregateDefensiveScore_Station() : x.ref_hab.SpaceCombatValue());
					TIFactionState ref_faction2 = x.ref_faction;
					if (ref_faction2 == null || !ref_faction2.permanentAlly(this.faction))
					{
						num = 1f / num;
					}
					return num;
				})
					.ToList<TIGameState>()
					.FirstOrDefault<TIGameState>();
				if (tigameState != null && (tigameState.ref_region == null || victoryCouncilor.OnEarth))
				{
					this.faction.AddGoal(new FactionGoal_TransportCouncilorsWithFleet(this.faction, 20, new List<TICouncilorState> { victoryCouncilor }, tigameState), HandleDuplicateGoalRule.ResetImportance, null);
				}
			}
		}

		// Token: 0x06003122 RID: 12578 RVA: 0x00107D38 File Offset: 0x00105F38
		public void ManageAttacks()
		{
			IEnumerable<TIGameState> attackTargets = this.GetAttackTargets();
			List<FactionGoal_AttackWithFleet> existingObjectiveAttacks = (from x in this.faction.GoalsOfType(GoalType.AttackWithFleet, false, true)
				select x as FactionGoal_AttackWithFleet into x
				where x.objectiveGoal
				select x).ToList<FactionGoal_AttackWithFleet>();
			List<TIGameState> list = attackTargets.Where<TIGameState>((TIGameState x) => existingObjectiveAttacks.None<FactionGoal_AttackWithFleet>((FactionGoal_AttackWithFleet y) => y.target() == x)).ToList<TIGameState>();
			int num = 3;
			if (list.Count == 0 || existingObjectiveAttacks.Count >= num)
			{
				return;
			}
			for (int i = 0; i < num - existingObjectiveAttacks.Count; i++)
			{
				IEnumerable<TIGameState> enumerable = list;
				Dictionary<TISpaceBodyState, List<TIGameState>> dictionary = (from x in enumerable
					where x.ref_system != null
					group x by x.ref_system).ToDictionary<IGrouping<TISpaceBodyState, TIGameState>, TISpaceBodyState, List<TIGameState>>((IGrouping<TISpaceBodyState, TIGameState> x) => x.Key, (IGrouping<TISpaceBodyState, TIGameState> x) => x.ToList<TIGameState>());
				if (dictionary.Count > 0)
				{
					List<TIGameState> list2;
					List<TIGameState> list3;
					List<TIGameState> list4;
					if (dictionary.TryGetValue(GameStateManager.Earth(), out list2))
					{
						enumerable = list2;
					}
					else if (dictionary.TryGetValue(GameStateManager.Mars(), out list3))
					{
						enumerable = list3;
					}
					else if (dictionary.TryGetValue(GameStateManager.Mercury(), out list4))
					{
						enumerable = list4;
					}
					else
					{
						enumerable = dictionary.MinBy<KeyValuePair<TISpaceBodyState, List<TIGameState>>, double>((KeyValuePair<TISpaceBodyState, List<TIGameState>> x) => x.Key.semiMajorAxis_AU).Value;
					}
					TIGameState tigameState = enumerable.SelectRandomItem<TIGameState>();
					FactionGoal_AttackWithFleet factionGoal_AttackWithFleet = new FactionGoal_AttackWithFleet(this.faction, 19, tigameState, false, this.objective, false);
					this.faction.AddGoal(factionGoal_AttackWithFleet, HandleDuplicateGoalRule.ResetImportance, null);
					list.Remove(tigameState);
				}
			}
		}

		// Token: 0x06003123 RID: 12579 RVA: 0x00107F50 File Offset: 0x00106150
		public IEnumerable<TIGameState> GetAttackTargets()
		{
			HashSet<TIGameState> hashSet = new HashSet<TIGameState>();
			HashSet<TIVictoryTemplate.VictoryConditionType> hashSet2 = new HashSet<TIVictoryTemplate.VictoryConditionType>
			{
				TIVictoryTemplate.VictoryConditionType.MaxProAlienFleetPower,
				TIVictoryTemplate.VictoryConditionType.MaxOtherFactionsFleetPower,
				TIVictoryTemplate.VictoryConditionType.FreePlanets_DefeatAliens,
				TIVictoryTemplate.VictoryConditionType.FreePlanets_DefeatAliensAndAllies,
				TIVictoryTemplate.VictoryConditionType.FreePlanets_DefeatEveryone,
				TIVictoryTemplate.VictoryConditionType.FreePlanets_DefeatAntiAlienFactions,
				TIVictoryTemplate.VictoryConditionType.FreePlanets_DefeatNonVeryProAlienFactions,
				TIVictoryTemplate.VictoryConditionType.FreePlanets_DefeatExtremists,
				TIVictoryTemplate.VictoryConditionType.FreeFleets_DefeatAliens,
				TIVictoryTemplate.VictoryConditionType.FreeFleets_DefeatAliensAndAllies,
				TIVictoryTemplate.VictoryConditionType.FreeFleets_DefeatEveryone,
				TIVictoryTemplate.VictoryConditionType.FreeFleets_DefeatAntiAlienFactions,
				TIVictoryTemplate.VictoryConditionType.FreeFleets_DefeatNonVeryProAlienFactions,
				TIVictoryTemplate.VictoryConditionType.FreeFleets_DefeatExtremists,
				TIVictoryTemplate.VictoryConditionType.FreeBases_DefeatAliens,
				TIVictoryTemplate.VictoryConditionType.FreeBases_DefeatAliensAndAllies,
				TIVictoryTemplate.VictoryConditionType.FreeBases_DefeatEveryone,
				TIVictoryTemplate.VictoryConditionType.FreeBases_DefeatAntiAlienFactions,
				TIVictoryTemplate.VictoryConditionType.FreeBases_DefeatNonVeryProAlienFactions,
				TIVictoryTemplate.VictoryConditionType.FreeBases_DefeatExtremists
			};
			foreach (TIVictoryTemplate.VictoryCondition victoryCondition in this.victoryTemplate.victoryConditions)
			{
				if (hashSet2.Contains(victoryCondition.conditionType))
				{
					List<TISpaceAssetState> list;
					this.victoryTemplate.SingleVictoryConditionDescriptionWithScore(this.faction, victoryCondition, out list);
					hashSet.UnionWith(list);
				}
			}
			return hashSet.Where<TIGameState>((TIGameState x) => x != null);
		}

		// Token: 0x040021FE RID: 8702
		public TIGameState victoryMissionTarget;

		// Token: 0x040021FF RID: 8703
		public string victoryTemplateName;

		// Token: 0x04002200 RID: 8704
		private TIVictoryTemplate _victoryTemplate;

		// Token: 0x04002201 RID: 8705
		public string victoryObjectiveTemplateName;
	}
}
