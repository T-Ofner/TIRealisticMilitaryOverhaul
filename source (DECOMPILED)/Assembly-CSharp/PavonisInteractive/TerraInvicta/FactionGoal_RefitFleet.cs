using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200074D RID: 1869
	public class FactionGoal_RefitFleet : FactionGoal_FixUpFleet
	{
		// Token: 0x060030A0 RID: 12448 RVA: 0x0010676E File Offset: 0x0010496E
		public FactionGoal_RefitFleet()
		{
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x00106778 File Offset: 0x00104978
		public FactionGoal_RefitFleet(TIFactionState faction, TISpaceFleetState fleet, TIHabState habDestination = null)
		{
			this.faction = faction;
			int num = Mathf.Clamp((3f * fleet.RelativeValueOfRefittedFleet).Round(), 1, 12);
			base.SetImportance(num);
			if (habDestination == null)
			{
				List<TIHabState> list = fleet.faction.ShipConstructionHabs(false, false);
				habDestination = ((list != null) ? list.MinBy<TIHabState, double>((TIHabState x) => TISpaceObjectState.MinDistanceBetweenTwoSpaceObjects_m(fleet, x.ref_spaceObject)) : null) ?? null;
			}
			base.destination = habDestination;
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x00106806 File Offset: 0x00104A06
		public static FactionGoal_RefitFleet CreateGoal(FactionGoal_RefitFleet p)
		{
			FactionGoal_RefitFleet factionGoal_RefitFleet = GameStateManager.CreateNewGameState<FactionGoal_RefitFleet>();
			factionGoal_RefitFleet.destination = p.destination;
			return factionGoal_RefitFleet;
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x00106819 File Offset: 0x00104A19
		public override void RemoveState()
		{
			GameStateManager.RemoveGameState<FactionGoal_RefitFleet>(base.ID, false);
		}

		// Token: 0x060030A4 RID: 12452 RVA: 0x00106828 File Offset: 0x00104A28
		public override GoalType GetGoalType()
		{
			return GoalType.RefitFleet;
		}

		// Token: 0x060030A5 RID: 12453 RVA: 0x0010682C File Offset: 0x00104A2C
		public override bool ValidNewGoal()
		{
			return base.destination != null;
		}

		// Token: 0x060030A6 RID: 12454 RVA: 0x0010683A File Offset: 0x00104A3A
		public override bool GoalFulfilled()
		{
			return base.assignedFleet != null && !base.assignedFleet.deleted && !base.assignedFleet.NeedsRefit();
		}

		// Token: 0x060030A7 RID: 12455 RVA: 0x00106868 File Offset: 0x00104A68
		public override bool ShouldDiscardGoal()
		{
			return base.assignedFleet == null || base.destination == null || base.assignedFleet.deleted || base.destination.deleted || !base.destination.AllowsShipConstruction(base.assignedFleet.faction, false, false) || base.importance <= 0;
		}

		// Token: 0x060030A8 RID: 12456 RVA: 0x001068D4 File Offset: 0x00104AD4
		public override bool InProgress()
		{
			return base.assignedFleet != null && !base.assignedFleet.deleted && base.destination != null && base.destination.AllowsShipConstruction(base.assignedFleet.faction, false, false);
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x00106924 File Offset: 0x00104B24
		public override bool NeedsShipsOrdered()
		{
			return false;
		}
	}
}
