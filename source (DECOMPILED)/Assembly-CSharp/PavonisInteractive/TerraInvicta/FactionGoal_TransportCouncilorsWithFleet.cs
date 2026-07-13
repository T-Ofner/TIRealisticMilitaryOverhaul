using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200074F RID: 1871
	public class FactionGoal_TransportCouncilorsWithFleet : FactionGoal_FleetCouncilorGoal
	{
		// Token: 0x060030B4 RID: 12468 RVA: 0x00106B08 File Offset: 0x00104D08
		public FactionGoal_TransportCouncilorsWithFleet()
		{
			if (this.assignedCouncilors == null)
			{
				this.assignedCouncilors = new List<TICouncilorState>();
			}
		}

		// Token: 0x060030B5 RID: 12469 RVA: 0x00106B6C File Offset: 0x00104D6C
		public FactionGoal_TransportCouncilorsWithFleet(TIFactionState faction, int importance, List<TICouncilorState> councilors, TIGameState destination)
		{
			this.faction = faction;
			base.SetImportance(importance);
			this.assignedCouncilors = new List<TICouncilorState>(councilors);
			base.councilorDestination = destination;
			if (faction.IsActiveHumanFaction)
			{
				this.preferredShipRoles.Add(ShipRole.TroopCarrier, 0.1f);
			}
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x00106BF8 File Offset: 0x00104DF8
		public static FactionGoal_TransportCouncilorsWithFleet CreateGoal(FactionGoal_TransportCouncilorsWithFleet p)
		{
			FactionGoal_TransportCouncilorsWithFleet factionGoal_TransportCouncilorsWithFleet = GameStateManager.CreateNewGameState<FactionGoal_TransportCouncilorsWithFleet>();
			factionGoal_TransportCouncilorsWithFleet.councilorDestination = p.councilorDestination;
			factionGoal_TransportCouncilorsWithFleet.assignedCouncilors = new List<TICouncilorState>(p.assignedCouncilors);
			return factionGoal_TransportCouncilorsWithFleet;
		}

		// Token: 0x060030B7 RID: 12471 RVA: 0x00106C1C File Offset: 0x00104E1C
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_TransportCouncilorsWithFleet>(base.ID, false);
		}

		// Token: 0x060030B8 RID: 12472 RVA: 0x00106C2B File Offset: 0x00104E2B
		public override GoalType GetGoalType()
		{
			return GoalType.TransportCouncilorsViaFleet;
		}

		// Token: 0x060030B9 RID: 12473 RVA: 0x00106C2F File Offset: 0x00104E2F
		public override TIGameState actor()
		{
			return base.assignedFleet;
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x00106C37 File Offset: 0x00104E37
		public override TIGameState target()
		{
			return base.councilorDestination;
		}

		// Token: 0x060030BB RID: 12475 RVA: 0x00106C3F File Offset: 0x00104E3F
		public override TIGameState location()
		{
			return base.councilorDestination;
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x00106C47 File Offset: 0x00104E47
		public override TIGameState goalProduct()
		{
			return base.assignedFleet;
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x00106C4F File Offset: 0x00104E4F
		public override bool ValidNewGoal()
		{
			return base.councilorDestination != null && this.faction.CanExplore(base.councilorDestination.ref_spaceObject);
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x00106C78 File Offset: 0x00104E78
		public override bool IsDuplicate(TIFactionGoalState testGoal, TIGameState testTarget)
		{
			FactionGoal_TransportCouncilorsWithFleet factionGoal_TransportCouncilorsWithFleet = testGoal as FactionGoal_TransportCouncilorsWithFleet;
			if (factionGoal_TransportCouncilorsWithFleet == null)
			{
				return false;
			}
			if (this.assignedCouncilors.NotAll<TICouncilorState>(new Func<TICouncilorState, bool>(factionGoal_TransportCouncilorsWithFleet.assignedCouncilors.Contains)))
			{
				return false;
			}
			if (testTarget == null)
			{
				testTarget = testGoal.target();
			}
			return testTarget == this.location() || (testTarget.isRegionState && this.location().isRegionState && testTarget.ref_spaceBody == this.location().ref_spaceBody);
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x00106D00 File Offset: 0x00104F00
		public override bool InProgress()
		{
			return base.assignedFleet != null && this.assignedCouncilors.Count > 0;
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x00106D20 File Offset: 0x00104F20
		public override bool ShouldDiscardGoal()
		{
			if (TIGameState.Valid(base.councilorDestination) && base.importance > 0 && this.assignedCouncilors.Count != 0)
			{
				return this.assignedCouncilors.All<TICouncilorState>((TICouncilorState x) => x == null || x.archived || x.status != CouncilorStatus.Active);
			}
			return true;
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x00106D7C File Offset: 0x00104F7C
		public override bool GoalFulfilled()
		{
			return this.assignedCouncilors.All<TICouncilorState>(delegate(TICouncilorState x)
			{
				if (x.location == base.councilorDestination)
				{
					return true;
				}
				if (x.OnEarth && base.councilorDestination.isRegionState)
				{
					TISpaceBodyState ref_spaceBody = base.councilorDestination.ref_spaceBody;
					return ref_spaceBody != null && ref_spaceBody.isEarth;
				}
				return false;
			});
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060030C2 RID: 12482 RVA: 0x00106D95 File Offset: 0x00104F95
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x00106D98 File Offset: 0x00104F98
		public override bool RequiresFleet()
		{
			return true;
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060030C4 RID: 12484 RVA: 0x00106D9B File Offset: 0x00104F9B
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_TransportCouncilorsWithFleet.fleetOps;
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x060030C5 RID: 12485 RVA: 0x00106DA2 File Offset: 0x00104FA2
		public override bool buildFleetsSequentially
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060030C6 RID: 12486 RVA: 0x00106DA5 File Offset: 0x00104FA5
		public override void ChangeTarget(TIGameState newTarget)
		{
			base.councilorDestination = newTarget;
		}

		// Token: 0x060030C7 RID: 12487 RVA: 0x00106DAE File Offset: 0x00104FAE
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x00106DB1 File Offset: 0x00104FB1
		public override ShipRole GetPrimaryShipRole()
		{
			return ShipRole.CouncilorTransport;
		}

		// Token: 0x060030C9 RID: 12489 RVA: 0x00106DB4 File Offset: 0x00104FB4
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return this.preferredShipRoles;
		}

		// Token: 0x060030CA RID: 12490 RVA: 0x00106DBC File Offset: 0x00104FBC
		public override bool ReadyForTransferToTarget(TISpaceFleetState fleet)
		{
			if (!TIGameState.Valid(fleet))
			{
				return false;
			}
			IEnumerable<TICouncilorState> enumerable = this.assignedCouncilors.Where<TICouncilorState>((TICouncilorState x) => x.location.ref_fleet != fleet);
			bool flag = fleet.SpaceCombatValue() >= base.desiredFleetCombatValue;
			bool flag2 = fleet.CanFulfillGoal(this, false);
			if (enumerable.Any<TICouncilorState>())
			{
				return !enumerable.First<TICouncilorState>().location.ref_system.isEarth || (flag2 && flag);
			}
			return flag2 && flag;
		}

		// Token: 0x060030CB RID: 12491 RVA: 0x00106E4A File Offset: 0x0010504A
		public override float ComputeDesiredFleetCombatValue()
		{
			return base.ComputeDesiredFleetCombatValue() * 1f;
		}

		// Token: 0x060030CC RID: 12492 RVA: 0x00106E58 File Offset: 0x00105058
		public override float GetDesiredAssaultCombatValue()
		{
			return 0f;
		}

		// Token: 0x060030CD RID: 12493 RVA: 0x00106E60 File Offset: 0x00105060
		public override void DailyGoalMaintenance()
		{
			base.DailyGoalMaintenance();
			if (TITimeState.Now().day % 9 != 0)
			{
				return;
			}
			if (this.faction.IsAlienFaction)
			{
				TIGameState tigameState = this.target();
				if (((tigameState != null) ? tigameState.ref_region : null) != null)
				{
					List<TIGameState> possibleTargets = new AlienCrashdownOperation().GetPossibleTargets(this.faction, null);
					bool flag = false;
					if (possibleTargets.Count == 0)
					{
						flag = true;
					}
					else if (!possibleTargets.Contains(this.target().ref_region))
					{
						TIRegionState tiregionState = AIEvaluators.SelectAlienCrashdownRegion(true, false);
						if (tiregionState != null && possibleTargets.Contains(tiregionState))
						{
							this.ChangeTarget(tiregionState);
							return;
						}
						flag = true;
					}
					if (flag)
					{
						TIRegionState tiregionState2 = AIEvaluators.SelectAlienCrashdownRegion(true, true);
						if (tiregionState2.antiSpaceDefenses)
						{
							if (!(from x in this.faction.GoalsOfType(GoalType.AttackWithFleet, false, true)
								where x.target() is TISpaceDefensesFacilityState
								select x).ToList<TIFactionGoalState>().Any<TIFactionGoalState>())
							{
								int num = Mathf.Min(base.importance + 1, 19);
								this.faction.AddGoal(new FactionGoal_AttackWithFleet(this.faction, num, tiregionState2.spaceDefenseFacility, false, null, false), HandleDuplicateGoalRule.ResetImportanceIfHigher, null);
								return;
							}
						}
						else
						{
							Log.Debug("There are no valid crashdown locations for alien armies and the AI does not know how to deal with it.", Array.Empty<object>());
						}
					}
				}
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x060030CE RID: 12494 RVA: 0x00106FA1 File Offset: 0x001051A1
		public override bool WantsAdditionalCouncilors
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060030CF RID: 12495 RVA: 0x00106FA4 File Offset: 0x001051A4
		public override bool ShouldUnassignCouncilor(TICouncilorState councilor)
		{
			return !TIGameState.Valid(councilor);
		}

		// Token: 0x060030D0 RID: 12496 RVA: 0x00106FB0 File Offset: 0x001051B0
		[return: TupleElementNames(new string[] { "Mission", "Target" })]
		public override IEnumerable<ValueTuple<TIMissionTemplate, TIGameState>> GetMissionOptions(TICouncilorState councilor)
		{
			if (base.assignedFleet != null && base.assignedFleet.ref_spaceBody == councilor.ref_spaceBody)
			{
				TIMissionTemplate timissionTemplate;
				if (councilor.OnEarth)
				{
					timissionTemplate = TIFactionState.orbitMission;
				}
				else
				{
					timissionTemplate = TIFactionState.transferMission;
				}
				if (timissionTemplate.GetValidTargets(councilor).Intersect<TIGameState>(base.assignedFleet.ships).Any<TIGameState>())
				{
					IEnumerable<TISpaceShipState> enumerable = base.assignedFleet.ships.Where<TISpaceShipState>((TISpaceShipState x) => x.role == ShipRole.CouncilorTransport);
					TISpaceShipState tispaceShipState;
					if (enumerable == null)
					{
						tispaceShipState = null;
					}
					else
					{
						tispaceShipState = enumerable.MaxBy<TISpaceShipState, float>((TISpaceShipState x) => x.AssaultCombatValue(false));
					}
					TISpaceShipState tispaceShipState2 = tispaceShipState;
					if (tispaceShipState2 == null)
					{
						IEnumerable<TISpaceShipState> enumerable2 = base.assignedFleet.ships.Where<TISpaceShipState>((TISpaceShipState x) => x.role == ShipRole.TroopCarrier || (this.faction.IsAlienFaction && x.HasSpecialModuleRule(SpecialModuleRule.Crashdown, false)));
						TISpaceShipState tispaceShipState3;
						if (enumerable2 == null)
						{
							tispaceShipState3 = null;
						}
						else
						{
							tispaceShipState3 = enumerable2.MaxBy<TISpaceShipState, float>((TISpaceShipState x) => x.AssaultCombatValue(false));
						}
						tispaceShipState2 = tispaceShipState3;
						if (tispaceShipState2 == null && this.faction.IsActiveHumanFaction)
						{
							tispaceShipState2 = (from x in base.assignedFleet.ships
								orderby x.combatant descending, !x.damaged descending, Mathf.Pow(x.currentMaxDeltaV_kps, 1.5f) * x.cruiseAcceleration_mps2 descending
								select x).FirstOrDefault<TISpaceShipState>();
						}
					}
					if (tispaceShipState2 != null)
					{
						return Enumerable.Empty<ValueTuple<TIMissionTemplate, TIGameState>>().Append(new ValueTuple<TIMissionTemplate, TIGameState>(TIFactionState.orbitMission, tispaceShipState2));
					}
				}
			}
			return base.GetMissionOptions(councilor);
		}

		// Token: 0x040021F8 RID: 8696
		public static readonly List<Type> fleetOps = new List<Type>(FactionGoal_Fleet.coreFleetOpsList) { typeof(AlienCrashdownOperation) };

		// Token: 0x040021F9 RID: 8697
		private readonly Dictionary<ShipRole, float> preferredShipRoles = new Dictionary<ShipRole, float>
		{
			{
				ShipRole.LS_Penetrator,
				1f
			},
			{
				ShipRole.LM_Interdictor,
				1f
			},
			{
				ShipRole.LL_Intruder,
				1f
			},
			{
				ShipRole.LM_Protector,
				1f
			}
		};
	}
}
