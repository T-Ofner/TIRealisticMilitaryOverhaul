using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000749 RID: 1865
	public class FactionGoal_SendFleet : FactionGoal_Fleet
	{
		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x0600305C RID: 12380 RVA: 0x0010617E File Offset: 0x0010437E
		// (set) Token: 0x0600305D RID: 12381 RVA: 0x00106186 File Offset: 0x00104386
		public TIOrbitState destination { get; protected set; }

		// Token: 0x0600305E RID: 12382 RVA: 0x0010618F File Offset: 0x0010438F
		public FactionGoal_SendFleet(TIFactionState faction, TIOrbitState destination)
		{
			this.faction = faction;
			this.destination = destination;
			base.SetImportance(5);
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x001061AC File Offset: 0x001043AC
		public FactionGoal_SendFleet()
		{
		}

		// Token: 0x06003060 RID: 12384 RVA: 0x001061B4 File Offset: 0x001043B4
		public static FactionGoal_SendFleet CreateGoal(FactionGoal_SendFleet p)
		{
			FactionGoal_SendFleet factionGoal_SendFleet = GameStateManager.CreateNewGameState<FactionGoal_SendFleet>();
			factionGoal_SendFleet.destination = p.destination;
			return factionGoal_SendFleet;
		}

		// Token: 0x06003061 RID: 12385 RVA: 0x001061C7 File Offset: 0x001043C7
		public override TIGameState actor()
		{
			return base.assignedFleet;
		}

		// Token: 0x06003062 RID: 12386 RVA: 0x001061CF File Offset: 0x001043CF
		public override TIGameState target()
		{
			return this.destination;
		}

		// Token: 0x06003063 RID: 12387 RVA: 0x001061D7 File Offset: 0x001043D7
		public override TIGameState location()
		{
			return this.destination;
		}

		// Token: 0x06003064 RID: 12388 RVA: 0x001061DF File Offset: 0x001043DF
		public override TIGameState goalProduct()
		{
			return base.assignedFleet;
		}

		// Token: 0x06003065 RID: 12389 RVA: 0x001061E7 File Offset: 0x001043E7
		public override bool RequiresFleet()
		{
			return true;
		}

		// Token: 0x06003066 RID: 12390 RVA: 0x001061EA File Offset: 0x001043EA
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x06003067 RID: 12391 RVA: 0x001061ED File Offset: 0x001043ED
		public override float ComputeDesiredFleetCombatValue()
		{
			return 0f;
		}

		// Token: 0x06003068 RID: 12392 RVA: 0x001061F4 File Offset: 0x001043F4
		public override float GetDesiredAssaultCombatValue()
		{
			return 0f;
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x001061FB File Offset: 0x001043FB
		public override ShipRole GetPrimaryShipRole()
		{
			return ShipRole.NoRole;
		}

		// Token: 0x0600306A RID: 12394 RVA: 0x00106200 File Offset: 0x00104400
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return Enums.ShipRoles.ToDictionary<ShipRole, ShipRole, float>((ShipRole x) => x, (ShipRole x) => 1f);
		}

		// Token: 0x0600306B RID: 12395 RVA: 0x00106258 File Offset: 0x00104458
		public override bool IsDuplicate(TIFactionGoalState testGoal, TIGameState testTarget)
		{
			FactionGoal_SendFleet factionGoal_SendFleet = testGoal as FactionGoal_SendFleet;
			return factionGoal_SendFleet != null && base.assignedFleet != null && base.assignedFleet == factionGoal_SendFleet.assignedFleet;
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x0600306C RID: 12396 RVA: 0x00106292 File Offset: 0x00104492
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_SendFleet.incompatibleFleetGoals;
			}
		}

		// Token: 0x0600306D RID: 12397 RVA: 0x00106299 File Offset: 0x00104499
		public override void ChangeTarget(TIGameState newTarget)
		{
			this.destination = ((newTarget != null) ? newTarget.ref_orbit : null);
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x0600306E RID: 12398 RVA: 0x001062AD File Offset: 0x001044AD
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_Fleet.coreFleetOpsList;
			}
		}

		// Token: 0x0600306F RID: 12399 RVA: 0x001062B4 File Offset: 0x001044B4
		public override bool NeedsShipsOrdered()
		{
			return false;
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x001062B7 File Offset: 0x001044B7
		public override GoalType GetGoalType()
		{
			return GoalType.SendFleet;
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x001062BB File Offset: 0x001044BB
		public override bool ValidNewGoal()
		{
			return TIGameState.Valid(this.destination);
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x001062C8 File Offset: 0x001044C8
		public override bool InProgress()
		{
			return TIGameState.Valid(base.assignedFleet) && TIGameState.Valid(this.destination);
		}

		// Token: 0x06003073 RID: 12403 RVA: 0x001062E4 File Offset: 0x001044E4
		public override bool GoalFulfilled()
		{
			TISpaceFleetState assignedFleet = base.assignedFleet;
			return ((assignedFleet != null) ? assignedFleet.ref_orbit : null) == this.destination;
		}

		// Token: 0x06003074 RID: 12404 RVA: 0x00106303 File Offset: 0x00104503
		public override bool ShouldDiscardGoal()
		{
			return !TIGameState.Valid(base.assignedFleet) || !TIGameState.Valid(this.destination) || base.importance <= 0;
		}

		// Token: 0x06003075 RID: 12405 RVA: 0x0010632D File Offset: 0x0010452D
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_SendFleet>(base.ID, false);
		}

		// Token: 0x06003076 RID: 12406 RVA: 0x0010633C File Offset: 0x0010453C
		public override void OnGoalDiscarded()
		{
			base.OnGoalDiscarded();
		}

		// Token: 0x06003077 RID: 12407 RVA: 0x00106344 File Offset: 0x00104544
		public override bool LeaveMyFleetAlone()
		{
			return true;
		}

		// Token: 0x040021F3 RID: 8691
		private static readonly List<GoalType> incompatibleFleetGoals = new List<GoalType>
		{
			GoalType.AttackWithFleet,
			GoalType.CaptureHab
		};
	}
}
