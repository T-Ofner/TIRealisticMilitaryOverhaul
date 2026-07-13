using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000322 RID: 802
public class UndockFromStationOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000D42 RID: 3394 RVA: 0x000424C8 File Offset: 0x000406C8
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000D43 RID: 3395 RVA: 0x000424CB File Offset: 0x000406CB
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000D44 RID: 3396 RVA: 0x000424CE File Offset: 0x000406CE
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet == actorState && actorState.ref_fleet.dockedAtStation;
	}

	// Token: 0x06000D45 RID: 3397 RVA: 0x000424EB File Offset: 0x000406EB
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_FleetDefaultTargetOnly);
	}

	// Token: 0x06000D46 RID: 3398 RVA: 0x000424F7 File Offset: 0x000406F7
	public override int SortOrder()
	{
		return 12;
	}

	// Token: 0x06000D47 RID: 3399 RVA: 0x000424FC File Offset: 0x000406FC
	private bool CanUndock(TIGameState actorState)
	{
		return actorState.ref_fleet == actorState && actorState.ref_fleet.dockedAtStation && actorState.ref_fleet.allShipsHaveDeltaV && !actorState.ref_fleet.transferAssigned && !actorState.ref_fleet.inCombatOrWaitingForCombat && actorState.ref_fleet.allShipsCanManeuver;
	}

	// Token: 0x06000D48 RID: 3400 RVA: 0x00042558 File Offset: 0x00040758
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return this.CanUndock(actorState) && base.ActorCanPerformOperation_PassInterruptCheck(actorState);
	}

	// Token: 0x06000D49 RID: 3401 RVA: 0x0004256C File Offset: 0x0004076C
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0.04f;
	}

	// Token: 0x06000D4A RID: 3402 RVA: 0x00042573 File Offset: 0x00040773
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState.ref_fleet.dockedLocation.ref_orbit };
	}

	// Token: 0x06000D4B RID: 3403 RVA: 0x00042590 File Offset: 0x00040790
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		TISpaceFleetState ref_fleet = actor.ref_fleet;
		foreach (TISpaceShipState tispaceShipState in ref_fleet.ships)
		{
			Vector3d vector3d = ref_fleet.dockedLocation.ref_hab.SpatialRotation * Vector3d.forward * 600.0;
			tispaceShipState.InitiateManeuverSequence(tispaceShipState.currentFleetOffset, tispaceShipState.fleetFormationOffset + vector3d * 0.5, tispaceShipState.fleetFormationOffset, ref_fleet.RotationNow);
		}
		return base.OperationConfirmed(actor, target, opCompleteDate);
	}

	// Token: 0x06000D4C RID: 3404 RVA: 0x00042648 File Offset: 0x00040848
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		if (this.CanUndock(actorState))
		{
			TIHabState ref_hab = actorState.ref_fleet.ref_hab;
			actorState.ref_fleet.DepartFromDockingLocation();
			TINotificationQueueState.LogFleetUndocked(actorState.ref_fleet, ref_hab);
		}
	}

	// Token: 0x04000E64 RID: 3684
	public const float UndockFromStationDuration_days = 0.04f;
}
