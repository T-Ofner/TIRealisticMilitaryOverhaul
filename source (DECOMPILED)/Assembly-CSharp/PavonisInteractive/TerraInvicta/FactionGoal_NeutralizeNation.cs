using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000725 RID: 1829
	public class FactionGoal_NeutralizeNation : FactionGoal_Nation
	{
		// Token: 0x06002D6E RID: 11630 RVA: 0x000F90CF File Offset: 0x000F72CF
		public FactionGoal_NeutralizeNation()
		{
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x000F90D7 File Offset: 0x000F72D7
		public FactionGoal_NeutralizeNation(TIFactionState faction, int importance, TINationState nation, TIObjectiveTemplate objective = null)
		{
			this.faction = faction;
			base.SetImportance(importance);
			base.nation = nation;
			this.objective = objective;
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x000F90FC File Offset: 0x000F72FC
		public static FactionGoal_NeutralizeNation CreateGoal(FactionGoal_NeutralizeNation prospectiveGoal)
		{
			FactionGoal_NeutralizeNation factionGoal_NeutralizeNation = GameStateManager.CreateNewGameState<FactionGoal_NeutralizeNation>();
			factionGoal_NeutralizeNation.nation = prospectiveGoal.nation;
			factionGoal_NeutralizeNation.objective = prospectiveGoal.objective;
			return factionGoal_NeutralizeNation;
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x000F911B File Offset: 0x000F731B
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_NeutralizeNation>(base.ID, false);
		}

		// Token: 0x06002D72 RID: 11634 RVA: 0x000F912A File Offset: 0x000F732A
		public override bool NationMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x000F912D File Offset: 0x000F732D
		public override bool NationPrioritiesGoal()
		{
			return true;
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x000F9130 File Offset: 0x000F7330
		public override GoalType GetGoalType()
		{
			return GoalType.NeutralizeNation;
		}

		// Token: 0x06002D75 RID: 11637 RVA: 0x000F9134 File Offset: 0x000F7334
		public override TIGameState actor()
		{
			if (!(base.nation.executiveFaction == this.faction))
			{
				return this.faction.ref_gameState;
			}
			return base.nation.ref_gameState;
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x000F9165 File Offset: 0x000F7365
		public override TIGameState target()
		{
			return base.nation;
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x000F916D File Offset: 0x000F736D
		public override TIGameState location()
		{
			return base.nation.capital;
		}

		// Token: 0x06002D78 RID: 11640 RVA: 0x000F917A File Offset: 0x000F737A
		public override TIGameState goalProduct()
		{
			return base.nation;
		}

		// Token: 0x06002D79 RID: 11641 RVA: 0x000F9182 File Offset: 0x000F7382
		public override bool ValidNewGoal()
		{
			return !this.ShouldDiscardGoal() && !this.GoalFulfilled();
		}

		// Token: 0x06002D7A RID: 11642 RVA: 0x000F9197 File Offset: 0x000F7397
		public override bool InProgress()
		{
			return true;
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x000F919A File Offset: 0x000F739A
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || base.nation == null || !base.nation.extant;
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x000F91C3 File Offset: 0x000F73C3
		public override bool GoalFulfilled()
		{
			return !base.nation.extant || (this.faction.IsAlienFaction && base.nation.CouncilControlPointFraction(GameStateManager.AlienProxy(), true, false) >= 1f);
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06002D7D RID: 11645 RVA: 0x000F91FF File Offset: 0x000F73FF
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_NeutralizeNation.missionModifiers;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06002D7E RID: 11646 RVA: 0x000F9206 File Offset: 0x000F7406
		public override List<Type> armyOperations
		{
			get
			{
				return FactionGoal_NeutralizeNation.armyOps;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06002D7F RID: 11647 RVA: 0x000F920D File Offset: 0x000F740D
		public override List<PolicyType> policiesAsNation
		{
			get
			{
				return PolicyManager.WeakenNationPolicyNames_SetPolicy;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06002D80 RID: 11648 RVA: 0x000F9214 File Offset: 0x000F7414
		public override List<PolicyType> factionLevelPoliciesAsNation
		{
			get
			{
				return PolicyManager.DegradeRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06002D81 RID: 11649 RVA: 0x000F921B File Offset: 0x000F741B
		public override List<PolicyType> policiesAtTarget
		{
			get
			{
				return PolicyManager.DegradeRelationsPolicyNames_SetPolicy;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06002D82 RID: 11650 RVA: 0x000F9222 File Offset: 0x000F7422
		public override List<PolicyType> factionLevelPoliciesAtTarget
		{
			get
			{
				return PolicyManager.DegradeRelationsPolicyNames_Faction;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06002D83 RID: 11651 RVA: 0x000F9229 File Offset: 0x000F7429
		public override Dictionary<PriorityType, int> prioritiesAsNation
		{
			get
			{
				return FactionGoal_NeutralizeNation.prioritySettings;
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06002D84 RID: 11652 RVA: 0x000F9230 File Offset: 0x000F7430
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_NeutralizeNation.incompatibleGoalsForTarget;
			}
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x000F9237 File Offset: 0x000F7437
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x000F923C File Offset: 0x000F743C
		public static bool ShouldNeutralizeNation(TIFactionState faction, TINationState enemy)
		{
			if (faction.enemyWarFactions.Contains(enemy.executiveFaction))
			{
				if (!faction.IsAlienFaction && enemy.alienNation)
				{
					return true;
				}
				if ((enemy.numControlPoints >= 4 || enemy.numStandardArmies > 0 || enemy.numNuclearWeapons > 0 || enemy.boostIncome_month_dekatons >= 1f || enemy.missionControl > 0) && enemy.CountFactionControlPoints(faction, true, true, true) == 0)
				{
					if (enemy.EnemyControlPoints(enemy.executiveFaction).All<TIControlPoint>((TIControlPoint x) => x.defended) && faction.FindGoals(TIFactionGoalState.CaptureNationGoals, faction, enemy, TIFactionState.GoalFilter.none, true).Count == 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x000F92FC File Offset: 0x000F74FC
		public override void DailyGoalMaintenance()
		{
			if (this.faction.IsAlienFaction)
			{
				return;
			}
			if (!FactionGoal_NeutralizeNation.ShouldNeutralizeNation(this.faction, base.nation))
			{
				base.SetImportance(0);
				return;
			}
			IEnumerable<FactionGoal_AttackWithFleet> enumerable = from x in this.faction.GoalsOfType(GoalType.AttackWithFleet, true, true).ConvertAll<FactionGoal_AttackWithFleet>((TIFactionGoalState x) => x as FactionGoal_AttackWithFleet)
				where x.bombardmentGoal && x.target().hasEarthMapObject
				select x;
			int num = enumerable.Count<FactionGoal_AttackWithFleet>();
			int num2 = this.faction.fleets.Count<TISpaceFleetState>(delegate(TISpaceFleetState x)
			{
				TIOrbitState ref_orbit = x.ref_orbit;
				return ref_orbit != null && ref_orbit.isEarthLEO && x.AssignedGoal() == null && x.BombardmentValue(x.ref_spaceBody) > 0f;
			});
			int num3 = Mathf.Clamp(2 - num, 0, num2);
			IOrderedEnumerable<TIArmyState> orderedEnumerable = from x in base.nation.armies
				orderby x.IsFighting(false) descending, x.strength
				select x;
			if (num3 == 0)
			{
				IEnumerable<FactionGoal_AttackWithFleet> enumerable2 = enumerable.Where<FactionGoal_AttackWithFleet>((FactionGoal_AttackWithFleet x) => x.target().isArmyState);
				if (this.faction.GoalsOfType(GoalType.NeutralizeNation, false, true).Max<TIFactionGoalState>((TIFactionGoalState x) => x.importance) == base.importance && num2 == 0)
				{
					num3 = 1;
				}
				else if (orderedEnumerable.Any<TIArmyState>() && enumerable2.Count<FactionGoal_AttackWithFleet>() == 0)
				{
					num3 = 1;
				}
			}
			int num4 = 0;
			List<TIFactionGoalState> list = new List<TIFactionGoalState>();
			List<TISpaceFleetState> list2 = new List<TISpaceFleetState>();
			int num5 = Mathf.Min(base.importance, 18);
			foreach (TIArmyState tiarmyState in orderedEnumerable)
			{
				TIFactionState faction = tiarmyState.faction;
				if ((faction == null || !faction.permanentAlly(this.faction)) && num4 < num3)
				{
					list.Add(this.faction.AddGoal(new FactionGoal_AttackWithFleet(this.faction, num5, tiarmyState, false, null, false), HandleDuplicateGoalRule.ResetImportanceIfHigher, null));
					num4++;
				}
				else
				{
					List<FactionGoal_AttackWithFleet> list3 = this.faction.GoalsWithTarget(tiarmyState, GoalType.AttackWithFleet, false).ConvertAll<FactionGoal_AttackWithFleet>((TIFactionGoalState x) => x as FactionGoal_AttackWithFleet);
					List<TISpaceFleetState> list4 = (from x in list3
						select x.assignedFleet into x
						where TIGameState.Valid(x)
						select x).ToList<TISpaceFleetState>();
					if (list4.Count > 0)
					{
						list2.AddRangeUnique<TISpaceFleetState>(list4);
					}
					list3.ForEach(delegate(FactionGoal_AttackWithFleet x)
					{
						x.SetImportance(0);
					});
				}
			}
			foreach (TIRegionSpaceFacilityState tiregionSpaceFacilityState in from x in base.nation.regions.SelectMany<TIRegionState, TIRegionSpaceFacilityState>((TIRegionState x) => x.spaceFacilities)
				where x.Extant()
				orderby x.region.antiSpaceDefenses, x.spaceFacilityType == SpaceFacilityType.missionControlFacility descending, x.GetAIValuation() descending
				select x)
			{
				if (num4 < num3)
				{
					list.Add(this.faction.AddGoal(new FactionGoal_AttackWithFleet(this.faction, num5 - 1, tiregionSpaceFacilityState, false, null, false), HandleDuplicateGoalRule.ResetImportance, null));
					num4++;
				}
				else
				{
					List<FactionGoal_AttackWithFleet> list5 = this.faction.GoalsWithTarget(tiregionSpaceFacilityState, GoalType.AttackWithFleet, false).ConvertAll<FactionGoal_AttackWithFleet>((TIFactionGoalState x) => x as FactionGoal_AttackWithFleet);
					List<TISpaceFleetState> list6 = (from x in list5
						select x.assignedFleet into x
						where TIGameState.Valid(x)
						select x).ToList<TISpaceFleetState>();
					if (list6.Count > 0)
					{
						list2.AddRangeUnique<TISpaceFleetState>(list6);
					}
					list5.ForEach(delegate(FactionGoal_AttackWithFleet x)
					{
						x.SetImportance(0);
					});
				}
			}
			foreach (TISpaceFleetState tispaceFleetState in list2.ToList<TISpaceFleetState>())
			{
				foreach (TIFactionGoalState tifactionGoalState in list.ToList<TIFactionGoalState>())
				{
					FactionGoal_Fleet factionGoal_Fleet = tifactionGoalState as FactionGoal_Fleet;
					if (factionGoal_Fleet.assignedFleet == null && tispaceFleetState.CanFulfillGoal(factionGoal_Fleet, false))
					{
						factionGoal_Fleet.AssignFleet(tispaceFleetState);
						list.Remove(tifactionGoalState);
						break;
					}
				}
			}
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x000F98E8 File Offset: 0x000F7AE8
		public override void OnGoalRemoved()
		{
			foreach (TIRegionSpaceFacilityState tiregionSpaceFacilityState in base.nation.regions.SelectMany<TIRegionState, TIRegionSpaceFacilityState>((TIRegionState x) => x.spaceFacilities))
			{
				this.faction.GoalsWithTarget(tiregionSpaceFacilityState, GoalType.AttackWithFleet, false).ForEach(delegate(TIFactionGoalState x)
				{
					x.SetImportance(0);
				});
			}
			foreach (TIArmyState tiarmyState in base.nation.armies)
			{
				this.faction.GoalsWithTarget(tiarmyState, GoalType.AttackWithFleet, false).ForEach(delegate(TIFactionGoalState x)
				{
					x.SetImportance(0);
				});
			}
		}

		// Token: 0x04002181 RID: 8577
		private static readonly Dictionary<string, float> missionModifiers = new Dictionary<string, float>
		{
			{ "Coup", 0f },
			{ "Crackdown", 5f },
			{ "GainInfluence", 0f },
			{ "EnthrallElites", 1f },
			{ "EnthrallPublic", 1f },
			{ "EnthrallUnalignedElites", 1f },
			{ "Propaganda", 0f },
			{ "Purge", 0f },
			{ "Unrest", 10f },
			{ "SabotageFacilities", 10f },
			{ "TerrorizeRegion", 10f },
			{ "Stabilize", 0f },
			{ "Advise", 0f },
			{ "AssumeControl", 5f },
			{ "BuildFacility", 5f }
		};

		// Token: 0x04002182 RID: 8578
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
				3
			},
			{
				PriorityType.Military_BuildNavy,
				0
			}
		};

		// Token: 0x04002183 RID: 8579
		private static readonly List<Type> armyOps = new List<Type>
		{
			typeof(DeployArmyOperation),
			typeof(RazeRegionOperation),
			typeof(AssaultSpaceFacilityOperation)
		};

		// Token: 0x04002184 RID: 8580
		private static readonly List<GoalType> incompatibleGoalsForTarget = new List<GoalType>
		{
			GoalType.CaptureNationClean,
			GoalType.ExpandNation,
			GoalType.DevelopNation,
			GoalType.MilitarizeNation,
			GoalType.SpaceifyNation
		};
	}
}
