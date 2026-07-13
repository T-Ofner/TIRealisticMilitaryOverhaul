using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000750 RID: 1872
	public class FactionGoal_SurveilEarth : FactionGoal_Fleet
	{
		// Token: 0x060030D4 RID: 12500 RVA: 0x00107220 File Offset: 0x00105420
		public FactionGoal_SurveilEarth()
		{
		}

		// Token: 0x060030D5 RID: 12501 RVA: 0x00107228 File Offset: 0x00105428
		public FactionGoal_SurveilEarth(TIFactionState faction, int importance)
		{
			this.faction = faction;
			base.SetImportance(importance);
		}

		// Token: 0x060030D6 RID: 12502 RVA: 0x0010723E File Offset: 0x0010543E
		public static FactionGoal_SurveilEarth CreateGoal(FactionGoal_SurveilEarth p)
		{
			return GameStateManager.CreateNewGameState<FactionGoal_SurveilEarth>();
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x00107245 File Offset: 0x00105445
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_SurveilEarth>(base.ID, false);
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x00107254 File Offset: 0x00105454
		public override GoalType GetGoalType()
		{
			return GoalType.SurveilEarth;
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x00107258 File Offset: 0x00105458
		public override TIGameState actor()
		{
			return base.assignedFleet;
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x00107260 File Offset: 0x00105460
		public override TIGameState target()
		{
			return GameStateManager.LEOStates()[0];
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x0010726D File Offset: 0x0010546D
		public override TIGameState location()
		{
			return this.target();
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x00107275 File Offset: 0x00105475
		public override TIGameState goalProduct()
		{
			return base.assignedFleet;
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x0010727D File Offset: 0x0010547D
		public override bool RequiresFleet()
		{
			return true;
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x00107280 File Offset: 0x00105480
		public override bool ValidNewGoal()
		{
			return true;
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x00107283 File Offset: 0x00105483
		public override bool InProgress()
		{
			return base.assignedFleet != null;
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x00107291 File Offset: 0x00105491
		public override bool IsDuplicate(TIFactionGoalState testGoal, TIGameState testTarget)
		{
			return base.assignedFleet != null && testGoal.ref_fleetGoal.assignedFleet == base.assignedFleet;
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x001072B9 File Offset: 0x001054B9
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0;
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x001072C7 File Offset: 0x001054C7
		public override bool GoalFulfilled()
		{
			return false;
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x060030E3 RID: 12515 RVA: 0x001072CA File Offset: 0x001054CA
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_SurveilEarth.fleetOps;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060030E4 RID: 12516 RVA: 0x001072D1 File Offset: 0x001054D1
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x001072D4 File Offset: 0x001054D4
		public override void ChangeTarget(TIGameState newTarget)
		{
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x001072D6 File Offset: 0x001054D6
		public override float ComputeDesiredFleetCombatValue()
		{
			return base.ComputeDesiredFleetCombatValue() / 2f;
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x001072E4 File Offset: 0x001054E4
		public override float GetDesiredAssaultCombatValue()
		{
			return 0f;
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x001072EB File Offset: 0x001054EB
		public override bool ReadyForTransferToTarget(TISpaceFleetState fleet)
		{
			return fleet != null && fleet.SpaceCombatValue() >= base.desiredFleetCombatValue && fleet.CanFulfillGoal(this, false);
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x0010730E File Offset: 0x0010550E
		public override ShipRole GetPrimaryShipRole()
		{
			return ShipRole.EarthSurveillance;
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x00107311 File Offset: 0x00105511
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return FactionGoal_SurveilEarth.preferredShipRoles;
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x00107318 File Offset: 0x00105518
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x040021FA RID: 8698
		public static readonly List<Type> fleetOps = new List<Type>(FactionGoal_Fleet.coreFleetOpsList) { typeof(AlienEarthSurveillanceOperation) };

		// Token: 0x040021FB RID: 8699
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
				1f
			}
		};
	}
}
