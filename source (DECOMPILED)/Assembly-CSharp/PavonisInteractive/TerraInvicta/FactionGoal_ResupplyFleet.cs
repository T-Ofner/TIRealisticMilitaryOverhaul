using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200074B RID: 1867
	public class FactionGoal_ResupplyFleet : FactionGoal_FixUpFleet
	{
		// Token: 0x0600308C RID: 12428 RVA: 0x00106487 File Offset: 0x00104687
		public FactionGoal_ResupplyFleet()
		{
		}

		// Token: 0x0600308D RID: 12429 RVA: 0x00106490 File Offset: 0x00104690
		public FactionGoal_ResupplyFleet(TIFactionState faction, TISpaceFleetState fleet, TIHabState habDestination = null)
		{
			this.faction = faction;
			base.SetImportance(5);
			if (habDestination == null)
			{
				IEnumerable<TIHabState> enumerable = from x in fleet.faction.ResupplyHabs(false, false)
					where x.IsSafeToVisit(fleet)
					select x;
				habDestination = ((enumerable != null) ? enumerable.MinBy<TIHabState, double>((TIHabState x) => TISpaceObjectState.MinDistanceBetweenTwoSpaceObjects_m(fleet, x.ref_spaceObject)) : null) ?? null;
			}
			base.resupplyHab = (base.destination = habDestination);
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x00106519 File Offset: 0x00104719
		public static FactionGoal_ResupplyFleet CreateGoal(FactionGoal_ResupplyFleet p)
		{
			FactionGoal_ResupplyFleet factionGoal_ResupplyFleet = GameStateManager.CreateNewGameState<FactionGoal_ResupplyFleet>();
			factionGoal_ResupplyFleet.destination = p.destination;
			return factionGoal_ResupplyFleet;
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x0010652C File Offset: 0x0010472C
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_ResupplyFleet>(base.ID, false);
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x0010653B File Offset: 0x0010473B
		public override GoalType GetGoalType()
		{
			return GoalType.ResupplyFleet;
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x0010653F File Offset: 0x0010473F
		public override bool ValidNewGoal()
		{
			return base.destination != null;
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x0010654D File Offset: 0x0010474D
		public override bool GoalFulfilled()
		{
			return base.assignedFleet != null && !base.assignedFleet.deleted && !base.assignedFleet.NeedsRearm() && !base.assignedFleet.AI_NeedsRefuel();
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x00106588 File Offset: 0x00104788
		public override bool ShouldDiscardGoal()
		{
			return base.assignedFleet == null || base.destination == null || base.assignedFleet.deleted || base.destination.deleted || !base.destination.AllowsResupply(base.assignedFleet.faction, true, false) || base.importance <= 0;
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x001065F3 File Offset: 0x001047F3
		public override bool InProgress()
		{
			return base.assignedFleet != null && base.destination != null && base.destination.AllowsResupply(base.assignedFleet.faction, true, false);
		}

		// Token: 0x06003095 RID: 12437 RVA: 0x0010662B File Offset: 0x0010482B
		public override bool NeedsShipsOrdered()
		{
			return false;
		}
	}
}
