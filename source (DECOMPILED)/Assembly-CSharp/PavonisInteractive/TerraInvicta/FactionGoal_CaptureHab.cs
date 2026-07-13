using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000746 RID: 1862
	public class FactionGoal_CaptureHab : FactionGoal_FleetCouncilorGoal
	{
		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06002FF8 RID: 12280 RVA: 0x0010541D File Offset: 0x0010361D
		// (set) Token: 0x06002FF9 RID: 12281 RVA: 0x00105425 File Offset: 0x00103625
		public TIHabState captureTarget { get; protected set; }

		// Token: 0x06002FFA RID: 12282 RVA: 0x0010542E File Offset: 0x0010362E
		public FactionGoal_CaptureHab()
		{
			if (this.assignedCouncilors == null)
			{
				this.assignedCouncilors = new List<TICouncilorState>();
			}
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x00105449 File Offset: 0x00103649
		public FactionGoal_CaptureHab(TIFactionState faction, int importance, TIHabState captureTarget, GoalType habBuildGoal)
		{
			this.faction = faction;
			base.SetImportance(importance);
			this.captureTarget = captureTarget;
			base.councilorDestination = captureTarget;
			this.subsequentGoals = new List<GoalType> { habBuildGoal };
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x00105480 File Offset: 0x00103680
		public static FactionGoal_CaptureHab CreateGoal(FactionGoal_CaptureHab p)
		{
			FactionGoal_CaptureHab factionGoal_CaptureHab = GameStateManager.CreateNewGameState<FactionGoal_CaptureHab>();
			factionGoal_CaptureHab.captureTarget = p.captureTarget;
			factionGoal_CaptureHab.councilorDestination = p.councilorDestination;
			return factionGoal_CaptureHab;
		}

		// Token: 0x06002FFD RID: 12285 RVA: 0x0010549F File Offset: 0x0010369F
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_CaptureHab>(base.ID, false);
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06002FFE RID: 12286 RVA: 0x001054B0 File Offset: 0x001036B0
		private bool accomplishWithoutFleet
		{
			get
			{
				if (!this.captureTarget.ref_naturalSpaceObject.isEarth && !(this.captureTarget.ref_naturalSpaceObject == GameStateManager.Luna()))
				{
					TILagrangePointState ref_lagrangePoint = this.captureTarget.ref_lagrangePoint;
					if (!(((ref_lagrangePoint != null) ? ref_lagrangePoint.ref_spaceBody : null) == GameStateManager.Luna()))
					{
						return this.assignedCouncilor != null && this.assignedCouncilor.location == this.captureTarget;
					}
				}
				return true;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06002FFF RID: 12287 RVA: 0x00105531 File Offset: 0x00103731
		public TICouncilorState assignedCouncilor
		{
			get
			{
				List<TICouncilorState> assignedCouncilors = this.assignedCouncilors;
				if (assignedCouncilors == null || assignedCouncilors.Count <= 0)
				{
					return null;
				}
				return this.assignedCouncilors[0];
			}
		}

		// Token: 0x06003000 RID: 12288 RVA: 0x00105558 File Offset: 0x00103758
		public override TIGameState actor()
		{
			TICouncilorState assignedCouncilor = this.assignedCouncilor;
			TIGameState tigameState;
			if ((tigameState = ((assignedCouncilor != null) ? assignedCouncilor.ref_gameState : null)) == null)
			{
				TISpaceFleetState assignedFleet = base.assignedFleet;
				if (assignedFleet == null)
				{
					return null;
				}
				tigameState = assignedFleet.ref_gameState;
			}
			return tigameState;
		}

		// Token: 0x06003001 RID: 12289 RVA: 0x00105581 File Offset: 0x00103781
		public override TIGameState target()
		{
			return this.captureTarget;
		}

		// Token: 0x06003002 RID: 12290 RVA: 0x00105589 File Offset: 0x00103789
		public override TIGameState location()
		{
			return this.captureTarget;
		}

		// Token: 0x06003003 RID: 12291 RVA: 0x00105591 File Offset: 0x00103791
		public override TIGameState goalProduct()
		{
			return this.captureTarget;
		}

		// Token: 0x06003004 RID: 12292 RVA: 0x0010559C File Offset: 0x0010379C
		public override bool ValidNewGoal()
		{
			if (this.captureTarget != null && this.faction.CanExplore(this.captureTarget.ref_spaceObject))
			{
				TIFactionState ref_faction = this.captureTarget.ref_faction;
				return ref_faction == null || !ref_faction.permanentAlly(this.faction);
			}
			return false;
		}

		// Token: 0x06003005 RID: 12293 RVA: 0x001055F0 File Offset: 0x001037F0
		public override bool InProgress()
		{
			return (TIGameState.Valid(this.assignedCouncilor) || TIGameState.Valid(base.assignedFleet)) && this.faction.AvailableMissionControl >= this.captureTarget.MissionControlCost(false, null);
		}

		// Token: 0x06003006 RID: 12294 RVA: 0x0010562B File Offset: 0x0010382B
		public override bool GoalFulfilled()
		{
			TIHabState captureTarget = this.captureTarget;
			return captureTarget != null && captureTarget.ref_faction.permanentAlly(this.faction);
		}

		// Token: 0x06003007 RID: 12295 RVA: 0x00105649 File Offset: 0x00103849
		public override GoalType GetGoalType()
		{
			return GoalType.CaptureHab;
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06003008 RID: 12296 RVA: 0x0010564D File Offset: 0x0010384D
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_CaptureHab.fleetOps;
			}
		}

		// Token: 0x06003009 RID: 12297 RVA: 0x00105654 File Offset: 0x00103854
		public override bool RequiresFleet()
		{
			return false;
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x0600300A RID: 12298 RVA: 0x00105657 File Offset: 0x00103857
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_CaptureHab.incompatibleFleetGoals;
			}
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x0010565E File Offset: 0x0010385E
		public override bool SpaceCombatGoal()
		{
			return true;
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x00105661 File Offset: 0x00103861
		public override bool FactionMissionModifyingGoal()
		{
			return true;
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x0600300D RID: 12301 RVA: 0x00105664 File Offset: 0x00103864
		public override Dictionary<string, float> missionPayoffMultipliersAgainstTarget
		{
			get
			{
				return FactionGoal_CaptureHab.missionModifiers;
			}
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x0010566B File Offset: 0x0010386B
		public override bool ReadyForTransferToTarget(TISpaceFleetState fleet)
		{
			return fleet != null && fleet.SpaceCombatValue() >= base.desiredFleetCombatValue && fleet.CanFulfillGoal(this, false) && fleet.AssaultCombatValue(false) >= this.GetDesiredAssaultCombatValue();
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x001056A4 File Offset: 0x001038A4
		public override bool NeedsShipsOrdered()
		{
			if (this.accomplishWithoutFleet)
			{
				return false;
			}
			if (!(base.assignedFleet == null) && !base.NeedsShipsOrdered())
			{
				return base.assignedFleet.AssaultCombatValue(false) + this.pendingFleets.Sum<TISpaceFleetState>((TISpaceFleetState x) => x.AssaultCombatValue(false)) + base.PendingShipTemplates().Sum<TISpaceShipTemplate>((TISpaceShipTemplate x) => x.AssaultCombatValue(false)) < this.GetDesiredAssaultCombatValue();
			}
			return true;
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x00105740 File Offset: 0x00103940
		public override ShipRole GetPrimaryShipRole()
		{
			return ShipRole.TroopCarrier;
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x00105743 File Offset: 0x00103943
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return FactionGoal_CaptureHab.preferredRoles;
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x0010574A File Offset: 0x0010394A
		public override void ChangeTarget(TIGameState newTarget)
		{
			this.captureTarget = ((newTarget != null) ? newTarget.ref_hab : null);
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x00105760 File Offset: 0x00103960
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			List<TIFactionGoalState> list = new List<TIFactionGoalState>();
			using (List<GoalType>.Enumerator enumerator = this.subsequentGoals.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					switch (enumerator.Current)
					{
					case GoalType.BuildFullStation:
						list.Add(new FactionGoal_BuildFullStation(this.faction, base.importance, this.captureTarget));
						break;
					case GoalType.BuildFullBase:
						list.Add(new FactionGoal_BuildFullBase(this.faction, base.importance, this.captureTarget));
						break;
					case GoalType.BuildMiningBase:
						list.Add(new FactionGoal_BuildMiningBase(this.faction, base.importance, this.captureTarget));
						break;
					case GoalType.BuildRefuellingStation:
						list.Add(new FactionGoal_BuildRefuellingStation(this.faction, base.importance, this.captureTarget));
						break;
					}
				}
			}
			return list;
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x00105850 File Offset: 0x00103A50
		public override float ComputeDesiredFleetCombatValue()
		{
			return FactionGoal_AttackWithFleet.ComputeDesiredFleetCombatValueForAttack(this.faction, this.target(), false, false);
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x00105865 File Offset: 0x00103A65
		public override float GetDesiredAssaultCombatValue()
		{
			return this.captureTarget.ref_hab.AssaultCombatValue(true) * 1.4f * this.faction.aiValues.riskAversion;
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x00105890 File Offset: 0x00103A90
		public override IEnumerable<TIMissionTemplate> GetUltimateMissionOptions()
		{
			if (this.assignedCouncilors.Count > 0)
			{
				return base.GetUltimateMissionOptions();
			}
			IEnumerable<TIMissionTemplate> enumerable = Enumerable.Empty<TIMissionTemplate>().Append(TIFactionState.controlHabMission);
			if (base.assignedFleet != null)
			{
				enumerable = enumerable.Append(TIFactionState.seizeHabMission);
			}
			return enumerable;
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x001058E0 File Offset: 0x00103AE0
		public override void DailyGoalMaintenance()
		{
			foreach (TICouncilorState ticouncilorState in this.assignedCouncilors.ToList<TICouncilorState>())
			{
				if (!TIGameState.Valid(ticouncilorState))
				{
					this.assignedCouncilors.Remove(ticouncilorState);
				}
			}
			base.DailyGoalMaintenance();
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x0010594C File Offset: 0x00103B4C
		public override bool ShouldDiscardGoal()
		{
			if (base.importance <= 0)
			{
				return true;
			}
			if (this.captureTarget == null || this.captureTarget.archived)
			{
				return true;
			}
			TIFactionState ref_faction = this.captureTarget.ref_faction;
			return (ref_faction != null && ref_faction.permanentAlly(this.faction)) || (base.importance < 20 && !base.objectiveGoal && base.Age_years >= 5f && !this.InProgress());
		}

		// Token: 0x040021E5 RID: 8677
		private static readonly Dictionary<string, float> missionModifiers = new Dictionary<string, float>
		{
			{ "ControlSpaceAsset", 5f },
			{ "SeizeSpaceAsset", 5f },
			{ "SabotageHabModule", 5f }
		};

		// Token: 0x040021E6 RID: 8678
		private static readonly List<GoalType> incompatibleFleetGoals = new List<GoalType>
		{
			GoalType.AttackWithFleet,
			GoalType.DefendWithFleet
		};

		// Token: 0x040021E7 RID: 8679
		private static readonly Dictionary<ShipRole, float> preferredRoles = new Dictionary<ShipRole, float>
		{
			{
				ShipRole.ML_Standoff,
				0.5f
			},
			{
				ShipRole.MM_SpaceSuperiority,
				0.5f
			},
			{
				ShipRole.MS_Strike,
				0.5f
			},
			{
				ShipRole.LL_Intruder,
				1f
			},
			{
				ShipRole.LM_Interdictor,
				1f
			},
			{
				ShipRole.LS_Penetrator,
				1f
			},
			{
				ShipRole.LM_Protector,
				0.5f
			}
		};

		// Token: 0x040021E8 RID: 8680
		public static readonly List<Type> fleetOps = new List<Type>(FactionGoal_Fleet.coreFleetOpsList) { typeof(AssaultHabOperation) };
	}
}
