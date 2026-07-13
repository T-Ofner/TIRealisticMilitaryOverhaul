using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000335 RID: 821
public class ScuttleShipsOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000E14 RID: 3604 RVA: 0x000471CE File Offset: 0x000453CE
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000E15 RID: 3605 RVA: 0x000471D1 File Offset: 0x000453D1
	public override int SortOrder()
	{
		return 24;
	}

	// Token: 0x06000E16 RID: 3606 RVA: 0x000471D5 File Offset: 0x000453D5
	public override bool UpdatePropulsionOnComplete()
	{
		return true;
	}

	// Token: 0x06000E17 RID: 3607 RVA: 0x000471D8 File Offset: 0x000453D8
	public override bool IsBlockingOperation()
	{
		return false;
	}

	// Token: 0x06000E18 RID: 3608 RVA: 0x000471DB File Offset: 0x000453DB
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return true;
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x000471DE File Offset: 0x000453DE
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return -1f;
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x000471E8 File Offset: 0x000453E8
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		if (actorState.ref_fleet.currentOperations.Count == 0 && !actorState.ref_fleet.transferAssigned && !actorState.ref_fleet.inCombatOrWaitingForCombat && !actorState.ref_fleet.underBombardment)
		{
			TIHabState ref_hab = actorState.ref_fleet.ref_hab;
			if (ref_hab == null || !ref_hab.underBombardment)
			{
				return actorState.ref_fleet.councilorPassengers.Count<TICouncilorState>((TICouncilorState x) => x.faction == actorState.ref_faction) == 0 || actorState.ref_fleet.dockedAtHab;
			}
		}
		return false;
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x000472AA File Offset: 0x000454AA
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Ships);
	}

	// Token: 0x06000E1C RID: 3612 RVA: 0x000472B6 File Offset: 0x000454B6
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
	}

	// Token: 0x06000E1D RID: 3613 RVA: 0x000472B8 File Offset: 0x000454B8
	public override bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost = null, Trajectory trajectory = null)
	{
		return target != null && target.ref_fleet.ships.Count > 0;
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x000472D8 File Offset: 0x000454D8
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x000472E6 File Offset: 0x000454E6
	public static void ScuttleShipsFromFleet(TISpaceFleetState fleet, List<TISpaceShipState> shipsToScuttle)
	{
		fleet.ScuttleShips(shipsToScuttle);
	}
}
