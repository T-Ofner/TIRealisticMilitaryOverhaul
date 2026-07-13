using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200074C RID: 1868
	public class FactionGoal_RepairFleet : FactionGoal_FixUpFleet
	{
		// Token: 0x06003096 RID: 12438 RVA: 0x0010662E File Offset: 0x0010482E
		public FactionGoal_RepairFleet()
		{
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x00106638 File Offset: 0x00104838
		public FactionGoal_RepairFleet(TIFactionState faction, TISpaceFleetState fleet, TIHabState habDestination = null)
		{
			this.faction = faction;
			base.SetImportance(5);
			if (habDestination == null)
			{
				List<TIHabState> list = fleet.faction.ShipConstructionHabs(false, false);
				habDestination = ((list != null) ? list.MinBy<TIHabState, double>((TIHabState x) => TISpaceObjectState.MinDistanceBetweenTwoSpaceObjects_m(fleet, x.ref_spaceObject)) : null) ?? null;
			}
			base.destination = habDestination;
		}

		// Token: 0x06003098 RID: 12440 RVA: 0x001066A7 File Offset: 0x001048A7
		public static FactionGoal_RepairFleet CreateGoal(FactionGoal_RepairFleet p)
		{
			FactionGoal_RepairFleet factionGoal_RepairFleet = GameStateManager.CreateNewGameState<FactionGoal_RepairFleet>();
			factionGoal_RepairFleet.destination = p.destination;
			return factionGoal_RepairFleet;
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x001066BA File Offset: 0x001048BA
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_RepairFleet>(base.ID, false);
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x001066C9 File Offset: 0x001048C9
		public override GoalType GetGoalType()
		{
			return GoalType.RepairFleet;
		}

		// Token: 0x0600309B RID: 12443 RVA: 0x001066CD File Offset: 0x001048CD
		public override bool ValidNewGoal()
		{
			return base.destination != null;
		}

		// Token: 0x0600309C RID: 12444 RVA: 0x001066DB File Offset: 0x001048DB
		public override bool GoalFulfilled()
		{
			return base.assignedFleet != null && !base.assignedFleet.NeedsRepair();
		}

		// Token: 0x0600309D RID: 12445 RVA: 0x001066FB File Offset: 0x001048FB
		public override bool ShouldDiscardGoal()
		{
			return base.assignedFleet == null || base.destination == null || !base.destination.CanPartiallyRepairFleet(base.assignedFleet) || base.importance <= 0;
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x0010673A File Offset: 0x0010493A
		public override bool InProgress()
		{
			return base.assignedFleet != null && base.destination != null && base.destination.CanPartiallyRepairFleet(base.assignedFleet);
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x0010676B File Offset: 0x0010496B
		public override bool NeedsShipsOrdered()
		{
			return false;
		}
	}
}
