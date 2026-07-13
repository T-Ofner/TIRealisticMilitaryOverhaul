using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using Unity.Entities;

// Token: 0x02000323 RID: 803
public class LaunchFromSurfaceOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000D4E RID: 3406 RVA: 0x00042689 File Offset: 0x00040889
	public override int SortOrder()
	{
		return 12;
	}

	// Token: 0x06000D4F RID: 3407 RVA: 0x0004268D File Offset: 0x0004088D
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000D50 RID: 3408 RVA: 0x00042690 File Offset: 0x00040890
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000D51 RID: 3409 RVA: 0x00042693 File Offset: 0x00040893
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet == actorState && actorState.ref_fleet.landed;
	}

	// Token: 0x06000D52 RID: 3410 RVA: 0x000426B0 File Offset: 0x000408B0
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return actorState.isSpaceFleetState && actorState.ref_fleet.landed && (double)actorState.ref_fleet.maxAcceleration_gs >= actorState.ref_fleet.dockedLocation.ref_habSite.parentBody.surfaceGravity_g && base.ActorCanPerformOperation_PassInterruptCheck(actorState) && actorState.ref_spaceBody.interfaceOrbits.Any<TIOrbitState>((TIOrbitState x) => (double)actorState.ref_fleet.currentDeltaV_kps >= x.DeltaVToReachFromSurface_kps(actorState.ref_fleet.dockedLocation.ref_habSite.latitude, (double)actorState.ref_fleet.maxAcceleration_mps2));
	}

	// Token: 0x06000D53 RID: 3411 RVA: 0x0004274C File Offset: 0x0004094C
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return (float)(target.ref_orbit.altitude_km / target.ref_orbit.averageOrbitalVelocity_kps) / 86400f;
	}

	// Token: 0x06000D54 RID: 3412 RVA: 0x0004276C File Offset: 0x0004096C
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return actorState.ref_fleet.dockedLocation.ref_habSite.parentBody.interfaceOrbits.Where<TIOrbitState>((TIOrbitState x) => (double)actorState.ref_fleet.currentDeltaV_kps >= x.DeltaVToReachFromSurface_kps(actorState.ref_fleet.dockedLocation.ref_habSite.latitude, (double)actorState.ref_fleet.maxAcceleration_mps2)).ToList<TIOrbitState>().ConvertAll<TIGameState>((TIOrbitState x) => x);
	}

	// Token: 0x06000D55 RID: 3413 RVA: 0x000427DF File Offset: 0x000409DF
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_OrbitFew);
	}

	// Token: 0x06000D56 RID: 3414 RVA: 0x000427EC File Offset: 0x000409EC
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState fleet = actorState.ref_fleet;
		if (fleet.landed && (double)fleet.maxAcceleration_gs >= fleet.dockedLocation.ref_habSite.parentBody.surfaceGravity_g && fleet.ref_spaceBody.interfaceOrbits.Any<TIOrbitState>((TIOrbitState x) => (double)fleet.currentDeltaV_kps >= x.DeltaVToReachFromSurface_kps(fleet.dockedLocation.ref_habSite.latitude, (double)fleet.maxAcceleration_mps2)))
		{
			TIOrbitState orbit = target.ref_orbit;
			TIHabSiteState launchSite = actorState.ref_fleet.dockedLocation.ref_habSite;
			fleet.ships.ForEach(delegate(TISpaceShipState x)
			{
				x.ConsumeDeltaV((float)orbit.DeltaVToReachFromSurface_kps(launchSite.latitude, (double)actorState.ref_fleet.maxAcceleration_mps2), true);
			});
			fleet.DepartFromDockingLocation();
			fleet.SetRandomizedOrbitFromState(orbit, true);
			fleet.ships.ForEach(delegate(TISpaceShipState x)
			{
				x.SetVisualizationDataDirty();
			});
			World.Active.GetExistingManager<SpaceObjectPositioning>().TriggerForceUpdate();
			GameControl.eventManager.TriggerEvent(new FleetArrivesAtDestination(fleet, orbit, true), null, new object[] { fleet, orbit, orbit.ref_spaceBody });
			TINotificationQueueState.LogFleetArrival(fleet, launchSite, orbit, false, false, new Dictionary<TIFactionState, string>());
		}
	}
}
