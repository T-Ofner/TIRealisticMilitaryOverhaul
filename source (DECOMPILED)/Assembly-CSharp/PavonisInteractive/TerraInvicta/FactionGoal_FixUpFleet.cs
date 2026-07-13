using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200074A RID: 1866
	public abstract class FactionGoal_FixUpFleet : FactionGoal_Fleet
	{
		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06003079 RID: 12409 RVA: 0x00106363 File Offset: 0x00104563
		// (set) Token: 0x0600307A RID: 12410 RVA: 0x0010636B File Offset: 0x0010456B
		public TIHabState destination { get; protected set; }

		// Token: 0x0600307B RID: 12411 RVA: 0x00106374 File Offset: 0x00104574
		public override TIGameState actor()
		{
			return base.assignedFleet;
		}

		// Token: 0x0600307C RID: 12412 RVA: 0x0010637C File Offset: 0x0010457C
		public override TIGameState target()
		{
			return this.destination;
		}

		// Token: 0x0600307D RID: 12413 RVA: 0x00106384 File Offset: 0x00104584
		public override TIGameState location()
		{
			return this.destination;
		}

		// Token: 0x0600307E RID: 12414 RVA: 0x0010638C File Offset: 0x0010458C
		public override TIGameState goalProduct()
		{
			return base.assignedFleet;
		}

		// Token: 0x0600307F RID: 12415 RVA: 0x00106394 File Offset: 0x00104594
		public override bool RequiresFleet()
		{
			return true;
		}

		// Token: 0x06003080 RID: 12416 RVA: 0x00106397 File Offset: 0x00104597
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x06003081 RID: 12417 RVA: 0x0010639A File Offset: 0x0010459A
		public override float ComputeDesiredFleetCombatValue()
		{
			return 0f;
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x001063A1 File Offset: 0x001045A1
		public override float GetDesiredAssaultCombatValue()
		{
			return 0f;
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x001063A8 File Offset: 0x001045A8
		public override ShipRole GetPrimaryShipRole()
		{
			return ShipRole.NoRole;
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x001063AC File Offset: 0x001045AC
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return Enums.ShipRoles.ToDictionary<ShipRole, ShipRole, float>((ShipRole x) => x, (ShipRole x) => 1f);
		}

		// Token: 0x06003085 RID: 12421 RVA: 0x00106404 File Offset: 0x00104604
		public override bool IsDuplicate(TIFactionGoalState testGoal, TIGameState testTarget)
		{
			FactionGoal_FixUpFleet factionGoal_FixUpFleet = testGoal as FactionGoal_FixUpFleet;
			return factionGoal_FixUpFleet != null && base.assignedFleet != null && base.assignedFleet == factionGoal_FixUpFleet.assignedFleet;
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06003086 RID: 12422 RVA: 0x0010643E File Offset: 0x0010463E
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return FactionGoal_FixUpFleet.incompatibleFleetGoals;
			}
		}

		// Token: 0x06003087 RID: 12423 RVA: 0x00106445 File Offset: 0x00104645
		public override void ChangeTarget(TIGameState newTarget)
		{
			this.destination = ((newTarget != null) ? newTarget.ref_hab : null);
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06003088 RID: 12424 RVA: 0x00106459 File Offset: 0x00104659
		public override List<Type> fleetOperations
		{
			get
			{
				return FactionGoal_Fleet.coreFleetOpsList;
			}
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x00106460 File Offset: 0x00104660
		public override bool NeedsShipsOrdered()
		{
			return false;
		}

		// Token: 0x040021F5 RID: 8693
		private static readonly List<GoalType> incompatibleFleetGoals = new List<GoalType>
		{
			GoalType.AttackWithFleet,
			GoalType.CaptureHab
		};
	}
}
