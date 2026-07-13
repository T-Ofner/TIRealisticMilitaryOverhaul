using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000739 RID: 1849
	public class FactionGoal_FoundBase : FactionGoal_FoundHab
	{
		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06002F20 RID: 12064 RVA: 0x00101A36 File Offset: 0x000FFC36
		// (set) Token: 0x06002F21 RID: 12065 RVA: 0x00101A3E File Offset: 0x000FFC3E
		public TIHabSiteState site { get; protected set; }

		// Token: 0x06002F22 RID: 12066 RVA: 0x00101A47 File Offset: 0x000FFC47
		public FactionGoal_FoundBase()
		{
		}

		// Token: 0x06002F23 RID: 12067 RVA: 0x00101A50 File Offset: 0x000FFC50
		public FactionGoal_FoundBase(TIFactionState faction, int importance, TIHabSiteState site, GoalType buildBaseGoal, List<TIHabModuleTemplate> requiredModules, GoalType buildStationGoal, bool setAsPrimaryHab = false, TIObjectiveTemplate objective = null)
		{
			this.faction = faction;
			base.SetImportance(importance);
			this.site = site;
			base.setAsPrimaryHab = setAsPrimaryHab;
			this.subsequentGoals = new List<GoalType> { buildBaseGoal, buildStationGoal };
			List<string> list;
			if (requiredModules == null)
			{
				list = null;
			}
			else
			{
				list = requiredModules.Select<TIHabModuleTemplate, string>((TIHabModuleTemplate x) => x.dataName).ToList<string>();
			}
			this.requiredModuleNames = list ?? new List<string>();
			this.objective = objective;
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x00101AE4 File Offset: 0x000FFCE4
		public static FactionGoal_FoundBase CreateGoal(FactionGoal_FoundBase p)
		{
			FactionGoal_FoundBase factionGoal_FoundBase = GameStateManager.CreateNewGameState<FactionGoal_FoundBase>();
			factionGoal_FoundBase.site = p.site;
			factionGoal_FoundBase.setAsPrimaryHab = p.setAsPrimaryHab;
			factionGoal_FoundBase.requiredModuleNames = new List<string>(p.requiredModuleNames);
			factionGoal_FoundBase.objective = p.objective;
			return factionGoal_FoundBase;
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x00101B20 File Offset: 0x000FFD20
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_FoundBase>(base.ID, false);
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x00101B30 File Offset: 0x000FFD30
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			int num = Mathf.Min(base.importance, 18);
			List<TIFactionGoalState> list = new List<TIFactionGoalState>();
			TIGameState tigameState = this.goalProduct();
			TIHabState tihabState = ((tigameState != null) ? tigameState.ref_hab : null);
			if (TIGameState.Valid(tihabState))
			{
				using (List<GoalType>.Enumerator enumerator = this.subsequentGoals.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						switch (enumerator.Current)
						{
						case GoalType.BuildFullStation:
							list.Add(new FactionGoal_FoundMaxStation(this.faction, num, tihabState.ref_spaceBody.interfaceOrbits.SelectRandomItem<TIOrbitState>(), GoalType.BuildFullStation, null, GoalType.DefendWithFleet, false, null));
							break;
						case GoalType.BuildFullBase:
							list.Add(new FactionGoal_BuildFullBase(this.faction, num, tihabState));
							break;
						case GoalType.BuildMiningBase:
							list.Add(new FactionGoal_BuildMiningBase(this.faction, num, tihabState));
							break;
						case GoalType.BuildRefuellingStation:
							list.Add(new FactionGoal_FoundPlatform(this.faction, num, tihabState.ref_spaceBody.interfaceOrbits.SelectRandomItem<TIOrbitState>(), GoalType.BuildRefuellingStation, null, GoalType.None));
							break;
						case GoalType.BuildSpecialtyStation:
							list.Add(new FactionGoal_FoundMaxStation(this.faction, num, tihabState.ref_spaceBody.interfaceOrbits.SelectRandomItem<TIOrbitState>(), GoalType.BuildSpecialtyStation, base.RequiredModules(), GoalType.DefendWithFleet, false, null));
							break;
						case GoalType.BuildSpecialtyBase:
							list.Add(new FactionGoal_BuildSpecialtyBase(this.faction, num, tihabState, base.RequiredModules(), base.setAsPrimaryHab, null));
							break;
						}
					}
				}
				if (!this.faction.IsAlienFaction)
				{
					if (tihabState.ref_spaceBody.habSites.Length <= 1)
					{
						if (!this.subsequentGoals.Any<GoalType>((GoalType x) => x == GoalType.BuildSpecialtyBase))
						{
							return list;
						}
					}
					int num2 = base.importance - 4 + tihabState.ref_spaceBody.habSites.Length;
					if (!this.subsequentGoals.Any<GoalType>((GoalType x) => x == GoalType.BuildFullBase))
					{
						if (!this.subsequentGoals.Any<GoalType>((GoalType x) => x == GoalType.BuildSpecialtyBase))
						{
							if (this.subsequentGoals.Any<GoalType>((GoalType x) => x == GoalType.BuildMiningBase))
							{
								num2 -= 6;
								goto IL_0258;
							}
							goto IL_0258;
						}
					}
					num2 += 3;
					IL_0258:
					num2 = Mathf.Min(num2, 18);
					TIFactionGoalState tifactionGoalState = this.faction.GoalsWithTarget(tihabState.ref_spaceBody, GoalType.DefendWithFleet, true).FirstOrDefault<TIFactionGoalState>();
					if (tifactionGoalState != null)
					{
						tifactionGoalState.SetImportance(Mathf.Max(tifactionGoalState.importance, num2));
					}
					else
					{
						list.Add(new FactionGoal_DefendWithFleet(this.faction, num2, tihabState.ref_spaceBody, ""));
					}
				}
			}
			return list;
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x00101E18 File Offset: 0x00100018
		public override GoalType GetGoalType()
		{
			return GoalType.FoundBase;
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x00101E1B File Offset: 0x0010001B
		public override TIGameState target()
		{
			return this.site;
		}

		// Token: 0x06002F29 RID: 12073 RVA: 0x00101E23 File Offset: 0x00100023
		public override TIGameState location()
		{
			return this.site;
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x00101E2B File Offset: 0x0010002B
		public override TIGameState goalProduct()
		{
			return this.site.hab;
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x00101E38 File Offset: 0x00100038
		public override bool ValidNewGoal()
		{
			return this.faction.EligibleforColonization(this.site) && !this.site.hasPlannedOrOperatingBase;
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x00101E5D File Offset: 0x0010005D
		public override bool ShouldDiscardGoal()
		{
			return this.site == null || base.ShouldDiscardGoal();
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06002F2D RID: 12077 RVA: 0x00101E7A File Offset: 0x0010007A
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_FoundBase.fleetOps;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06002F2E RID: 12078 RVA: 0x00101E81 File Offset: 0x00100081
		public override List<Type> spaceOperations
		{
			get
			{
				return FactionGoal_FoundBase.spaceOps;
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06002F2F RID: 12079 RVA: 0x00101E88 File Offset: 0x00100088
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x00101E8B File Offset: 0x0010008B
		public override void ChangeTarget(TIGameState newTarget)
		{
			this.site = ((newTarget != null) ? newTarget.ref_habSite : null);
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x00101EA0 File Offset: 0x001000A0
		public override void DailyGoalMaintenance()
		{
			base.DailyGoalMaintenance();
			if (!this.site.hasPlannedOrOperatingBase || !(this.site.hab.faction != this.faction))
			{
				return;
			}
			if (base.assignedFleet != null && (base.assignedFleet.transferAssigned || base.assignedFleet.ref_system == this.site.ref_system) && ((base.assignedFleet.BombardmentValue(this.site.ref_spaceBody) > 0f && !this.faction.permanentAlly(this.site.hab.faction) && !this.site.hab.anyCoreCompleted) || this.site.hab.SpaceCombatValue() == 0f))
			{
				return;
			}
			if (this.faction.AI_AtWarWithFaction(this.site.hab.faction))
			{
				if (this.faction.IsActiveHumanFaction && this.faction.fleets.Any<TISpaceFleetState>((TISpaceFleetState x) => x.AssaultCombatValue(false) > this.site.hab.AssaultCombatValue(true) && this.faction.GoalsWithTarget(this.site.hab, new List<GoalType> { GoalType.AttackWithFleet }, true).Count == 0))
				{
					GoalType goalType = GoalType.None;
					if (this.subsequentGoals.Count > 0)
					{
						if (this.subsequentGoals.Any<GoalType>((GoalType x) => TIFactionGoalState.BuildHabGoals.Contains(x)))
						{
							goalType = this.subsequentGoals.First<GoalType>((GoalType x) => TIFactionGoalState.BuildHabGoals.Contains(x));
						}
					}
					this.faction.AddGoal(new FactionGoal_CaptureHab(this.faction, base.importance, this.site.hab, goalType), HandleDuplicateGoalRule.ResetImportanceIfHigher, null);
					base.SetImportance(0);
					return;
				}
				int num = Mathf.Min(base.importance, 18);
				this.faction.AddGoal(new FactionGoal_AttackWithFleet(this.faction, num, this.site.hab, true, null, true), HandleDuplicateGoalRule.ResetImportanceIfHigher, null);
				base.SetImportance(0);
				return;
			}
			else
			{
				List<TIHabSiteState> list = this.site.parentBody.habSites.Where<TIHabSiteState>((TIHabSiteState x) => !x.hasPlannedOrOperatingBase).ToList<TIHabSiteState>();
				if (list.Count == 0)
				{
					list = this.site.parentBody.habSitesInSystem.Where<TIHabSiteState>((TIHabSiteState x) => !x.hasPlannedOrOperatingBase).ToList<TIHabSiteState>();
				}
				if (list.Count <= 0)
				{
					base.SetImportance(0);
					return;
				}
				AIEvaluators.EvaluateHabSite(this.faction, this.site, false, false, true);
				TIHabSiteState tihabSiteState = list.MaxBy<TIHabSiteState, float>((TIHabSiteState x) => AIEvaluators.EvaluateHabSite(this.faction, x, false, false, true));
				if (AIEvaluators.EvaluateHabSite(this.faction, this.site, false, false, true) * 0.5f <= AIEvaluators.EvaluateHabSite(this.faction, tihabSiteState, false, false, true))
				{
					this.ChangeTarget(tihabSiteState);
					return;
				}
				base.SetImportance(0);
				return;
			}
		}

		// Token: 0x040021C8 RID: 8648
		private static readonly List<Type> spaceOps = new List<Type>
		{
			typeof(FoundOutpostOperation),
			typeof(FoundSettlementOperation),
			typeof(FoundColonyOperation)
		};

		// Token: 0x040021C9 RID: 8649
		private static readonly List<Type> fleetOps = new List<Type>(FactionGoal_Fleet.coreFleetOpsList)
		{
			typeof(FoundFusionOutpostOperation),
			typeof(FoundFissionOutpostOperation),
			typeof(FoundSolarOutpostOperation),
			typeof(BombardOperation_Low),
			typeof(BombardOperation_Med),
			typeof(BombardOperation_High)
		};
	}
}
