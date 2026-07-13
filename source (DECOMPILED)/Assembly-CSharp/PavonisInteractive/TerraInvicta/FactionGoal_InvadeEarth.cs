using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000751 RID: 1873
	public class FactionGoal_InvadeEarth : FactionGoal_Fleet
	{
		// Token: 0x060030ED RID: 12525 RVA: 0x00107385 File Offset: 0x00105585
		public FactionGoal_InvadeEarth()
		{
		}

		// Token: 0x060030EE RID: 12526 RVA: 0x0010738D File Offset: 0x0010558D
		public FactionGoal_InvadeEarth(TIFactionState faction, int importance)
		{
			this.faction = faction;
			base.SetImportance(importance);
			this.subsequentGoals = new List<GoalType>
			{
				GoalType.DefendWithFleet,
				GoalType.InvadeEarth
			};
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x001073BE File Offset: 0x001055BE
		public static FactionGoal_InvadeEarth CreateGoal(FactionGoal_InvadeEarth p)
		{
			return GameStateManager.CreateNewGameState<FactionGoal_InvadeEarth>();
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x001073C5 File Offset: 0x001055C5
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_InvadeEarth>(base.ID, false);
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x001073D4 File Offset: 0x001055D4
		public override GoalType GetGoalType()
		{
			return GoalType.InvadeEarth;
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x001073D8 File Offset: 0x001055D8
		public override TIGameState actor()
		{
			return base.assignedFleet;
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x001073E0 File Offset: 0x001055E0
		public override TIGameState target()
		{
			return GameStateManager.LEOStates()[0];
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x001073ED File Offset: 0x001055ED
		public override TIGameState location()
		{
			return this.target();
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x001073F5 File Offset: 0x001055F5
		public override TIGameState goalProduct()
		{
			return base.assignedFleet;
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x001073FD File Offset: 0x001055FD
		public override bool RequiresFleet()
		{
			return true;
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x00107400 File Offset: 0x00105600
		public override bool ValidNewGoal()
		{
			return true;
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x00107403 File Offset: 0x00105603
		public override bool InProgress()
		{
			return base.assignedFleet != null;
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x00107411 File Offset: 0x00105611
		public override bool IsDuplicate(TIFactionGoalState testGoal, TIGameState testTarget)
		{
			return base.assignedFleet != null && testGoal.ref_fleetGoal.assignedFleet == base.assignedFleet;
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x00107439 File Offset: 0x00105639
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0;
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x00107447 File Offset: 0x00105647
		public override bool GoalFulfilled()
		{
			TISpaceFleetState assignedFleet = base.assignedFleet;
			return ((assignedFleet != null) ? assignedFleet.location : null) == this.target() && !base.assignedFleet.HasSpecialModuleCapability(SpecialModuleRule.LandArmy);
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060030FC RID: 12540 RVA: 0x0010747A File Offset: 0x0010567A
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_InvadeEarth.fleetOps;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x060030FD RID: 12541 RVA: 0x00107481 File Offset: 0x00105681
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x00107484 File Offset: 0x00105684
		public override void ChangeTarget(TIGameState newTarget)
		{
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x060030FF RID: 12543 RVA: 0x00107486 File Offset: 0x00105686
		public override bool buildFleetsSequentially
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x00107489 File Offset: 0x00105689
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return new List<TIFactionGoalState>();
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x00107490 File Offset: 0x00105690
		public override void OnGoalComplete()
		{
			TISpaceFleetState assignedFleet = base.assignedFleet;
			List<TISpaceFleetState> list = new List<TISpaceFleetState>();
			List<TISpaceFleetState> list2 = new List<TISpaceFleetState>();
			TISpaceFleetState tispaceFleetState = null;
			foreach (TISpaceFleetState tispaceFleetState2 in this.faction.fleets)
			{
				if (tispaceFleetState2 != base.assignedFleet)
				{
					FactionGoal_Fleet factionGoal_Fleet = tispaceFleetState2.AssignedGoal();
					if (factionGoal_Fleet != null && factionGoal_Fleet.GetGoalType() == GoalType.JoinFleet && factionGoal_Fleet.target() == assignedFleet)
					{
						if (tispaceFleetState2.InvasionFleet())
						{
							list.Add(tispaceFleetState2);
						}
						else
						{
							list2.Add(tispaceFleetState2);
						}
					}
				}
			}
			if (list.Count > 0)
			{
				TISpaceFleetState tispaceFleetState3 = list.MinBy<TISpaceFleetState, double>((TISpaceFleetState x) => TISpaceObjectState.ExactDistanceBetweenTwoSpaceObjects_m(x, GameStateManager.Earth()));
				this.AssignFleet(tispaceFleetState3);
				tispaceFleetState = tispaceFleetState3;
				using (List<TISpaceFleetState>.Enumerator enumerator = list2.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TISpaceFleetState tispaceFleetState4 = enumerator.Current;
						this.faction.AddGoal(new FactionGoal_JoinFleet(this.faction, tispaceFleetState), HandleDuplicateGoalRule.Ignore, tispaceFleetState4);
					}
					goto IL_012A;
				}
			}
			base.OnGoalComplete();
			IL_012A:
			if (TIGameState.Valid(assignedFleet))
			{
				if (tispaceFleetState != null)
				{
					this.faction.AddGoal(new FactionGoal_JoinFleet(this.faction, tispaceFleetState), HandleDuplicateGoalRule.Ignore, assignedFleet);
					return;
				}
				TIFactionGoalState tifactionGoalState = this.faction.GoalsOfType(GoalType.SecureEarthSpace, false, true).FirstOrDefault<TIFactionGoalState>();
				if (tifactionGoalState != null)
				{
					FactionGoal_SecureEarthSpace factionGoal_SecureEarthSpace = tifactionGoalState as FactionGoal_SecureEarthSpace;
					if (TIGameState.Valid(factionGoal_SecureEarthSpace.assignedFleet) && factionGoal_SecureEarthSpace.assignedFleet.location.ref_naturalSpaceObject.isEarth)
					{
						this.faction.AddGoal(new FactionGoal_JoinFleet(this.faction, factionGoal_SecureEarthSpace.assignedFleet), HandleDuplicateGoalRule.Ignore, assignedFleet);
						return;
					}
					TISpaceFleetState tispaceFleetState5 = null;
					if (TIGameState.Valid(factionGoal_SecureEarthSpace.assignedFleet))
					{
						tispaceFleetState5 = factionGoal_SecureEarthSpace.assignedFleet;
					}
					factionGoal_SecureEarthSpace.AssignFleet(assignedFleet);
					if (tispaceFleetState5 != null)
					{
						this.faction.AddGoal(new FactionGoal_JoinFleet(this.faction, factionGoal_SecureEarthSpace.assignedFleet), HandleDuplicateGoalRule.Ignore, tispaceFleetState5);
						return;
					}
				}
				else
				{
					this.faction.AddGoal(new FactionGoal_SecureEarthSpace(this.faction, 10), HandleDuplicateGoalRule.ResetImportanceIfHigher, assignedFleet);
				}
			}
		}

		// Token: 0x06003102 RID: 12546 RVA: 0x001076F0 File Offset: 0x001058F0
		public override ShipRole GetPrimaryShipRole()
		{
			return ShipRole.ArmyCarrier;
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x001076F3 File Offset: 0x001058F3
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return FactionGoal_InvadeEarth.preferredShipRoles;
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06003104 RID: 12548 RVA: 0x001076FC File Offset: 0x001058FC
		public float ProspectiveInvasionCombatValue
		{
			get
			{
				TISpaceFleetState assignedFleet = base.assignedFleet;
				return ((assignedFleet != null) ? assignedFleet.InvasionCombatValue() : 0f) + this.pendingFleets.Sum<TISpaceFleetState>((TISpaceFleetState x) => x.InvasionCombatValue()) + base.PendingShipTemplates().Sum<TISpaceShipTemplate>((TISpaceShipTemplate x) => x.InvasionCombatValue());
			}
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x00107775 File Offset: 0x00105975
		public override bool NeedsPrimaryRoleOrdered(List<TISpaceShipTemplate> pendingShipTemplates)
		{
			return this.ProspectiveInvasionCombatValue < this.GetDesiredAssaultCombatValue();
		}

		// Token: 0x06003106 RID: 12550 RVA: 0x00107788 File Offset: 0x00105988
		public override float ComputeDesiredFleetCombatValue()
		{
			TISpaceFleetState assignedFleet = base.assignedFleet;
			float num;
			if (assignedFleet == null)
			{
				num = 1f;
			}
			else
			{
				num = assignedFleet.ships.Where<TISpaceShipState>((TISpaceShipState x) => x.role == this.GetPrimaryShipRole()).Sum<TISpaceShipState>((TISpaceShipState x) => x.SpaceCombatValue(false, 0f));
			}
			return num + base.ComputeDesiredFleetCombatValue();
		}

		// Token: 0x06003107 RID: 12551 RVA: 0x001077E8 File Offset: 0x001059E8
		public override float GetDesiredAssaultCombatValue()
		{
			return TemplateManager.global.AssaultValue_AlienArmy * (float)TemplateManager.global.alienArmiesFromLanding + Mathf.Clamp(TemplateManager.global.AssaultValue_AlienArmy * (float)(this.faction.armiesLost[ArmyType.AlienInvader] - TemplateManager.global.AI_invaderArmiesLostBeforeBuildup), 0f, TemplateManager.global.AssaultValue_AlienArmy * 12f);
		}

		// Token: 0x06003108 RID: 12552 RVA: 0x0010784E File Offset: 0x00105A4E
		public override bool ReadyForTransferToTarget(TISpaceFleetState fleet)
		{
			return fleet != null && fleet.SpaceCombatValue() >= base.desiredFleetCombatValue && fleet.CanFulfillGoal(this, false) && fleet.InvasionCombatValue() >= this.GetDesiredAssaultCombatValue();
		}

		// Token: 0x06003109 RID: 12553 RVA: 0x00107884 File Offset: 0x00105A84
		public override void DailyGoalMaintenance()
		{
			base.DailyGoalMaintenance();
			if (TITimeState.Now().day % 8 != 0)
			{
				return;
			}
			if (new AlienLandArmyOperation().GetPossibleTargets(this.faction, null).Count == 0)
			{
				string dataName = OperationsManager.operationsLookup[typeof(AlienLandArmyOperation)].GetTemplate().dataName;
				TIRegionState tiregionState = AIEvaluators.SelectAlienArmyLandingRegion(true);
				if (tiregionState != null && tiregionState.antiSpaceDefenses)
				{
					if (!(from x in this.faction.GoalsOfType(GoalType.AttackWithFleet, false, true)
						where x.target() is TISpaceDefensesFacilityState
						select x).ToList<TIFactionGoalState>().Any<TIFactionGoalState>())
					{
						int num = Mathf.Min(base.importance + 1, 19);
						this.faction.AddGoal(new FactionGoal_AttackWithFleet(this.faction, num, tiregionState.spaceDefenseFacility, false, null, false), HandleDuplicateGoalRule.ResetImportanceIfHigher, null);
						return;
					}
				}
				else
				{
					Log.Debug("There are no valid landing locations for alien armies and the AI does not know how to deal with it.", Array.Empty<object>());
				}
			}
		}

		// Token: 0x040021FC RID: 8700
		public static readonly List<Type> fleetOps = new List<Type>(FactionGoal_Fleet.coreFleetOpsList) { typeof(AlienLandArmyOperation) };

		// Token: 0x040021FD RID: 8701
		private static readonly Dictionary<ShipRole, float> preferredShipRoles = new Dictionary<ShipRole, float>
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
				0.75f
			}
		};
	}
}
