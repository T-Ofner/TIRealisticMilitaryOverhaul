using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000336 RID: 822
public class RemoteRefuelFleetOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000E21 RID: 3617 RVA: 0x000472F7 File Offset: 0x000454F7
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000E22 RID: 3618 RVA: 0x000472FA File Offset: 0x000454FA
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000E23 RID: 3619 RVA: 0x000472FD File Offset: 0x000454FD
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.NeedsRefuel() && actorState.ref_fleet.currentOperations.Count == 0;
	}

	// Token: 0x06000E24 RID: 3620 RVA: 0x00047321 File Offset: 0x00045521
	public override int SortOrder()
	{
		return 6;
	}

	// Token: 0x06000E25 RID: 3621 RVA: 0x00047324 File Offset: 0x00045524
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (!ref_fleet.transferAssigned && !ref_fleet.inCombatOrWaitingForCombat && ref_fleet.CurrentOperations().Count == 0 && ref_fleet.NeedsRefuel())
		{
			base.ActorCanPerformOperation_PassInterruptCheck(actorState);
		}
		return false;
	}

	// Token: 0x06000E26 RID: 3622 RVA: 0x00047366 File Offset: 0x00045566
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Self);
	}

	// Token: 0x06000E27 RID: 3623 RVA: 0x00047372 File Offset: 0x00045572
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000E28 RID: 3624 RVA: 0x00047380 File Offset: 0x00045580
	public override bool UseResourceCostDuration()
	{
		return true;
	}

	// Token: 0x06000E29 RID: 3625 RVA: 0x00047383 File Offset: 0x00045583
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return -1f;
	}

	// Token: 0x06000E2A RID: 3626 RVA: 0x0004738C File Offset: 0x0004558C
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		foreach (TISpaceShipState tispaceShipState in actorState.ref_fleet.ships)
		{
			tispaceShipState.plannedResupplyAndRepair.ProcessResupplyAndRepair(tispaceShipState);
		}
	}
}
