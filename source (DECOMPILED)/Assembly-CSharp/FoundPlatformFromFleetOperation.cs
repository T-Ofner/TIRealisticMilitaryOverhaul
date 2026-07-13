using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000307 RID: 775
public abstract class FoundPlatformFromFleetOperation : FoundHabFromFleetOperation
{
	// Token: 0x06000C8E RID: 3214 RVA: 0x000409EE File Offset: 0x0003EBEE
	public virtual bool DestroyShipOnExecute()
	{
		return false;
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x000409F1 File Offset: 0x0003EBF1
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_FleetDefaultTargetOnly);
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x00040A00 File Offset: 0x0003EC00
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (!ref_fleet.dockedOrLanded && !ref_fleet.inTransfer && !ref_fleet.inCombatOrWaitingForCombat && base.ActorCanPerformOperation_PassInterruptCheck(actorState) && ref_fleet.faction.AvailableMissionControl >= -this.CoreModule(ref_fleet.faction.IsAlienFaction).missionControl)
		{
			TIOrbitState ref_orbit = ref_fleet.location.ref_orbit;
			return ref_orbit != null && ref_orbit.NewStationAllowed(this.GetTier(), null);
		}
		return false;
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x00040A78 File Offset: 0x0003EC78
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		List<TIGameState> list = new List<TIGameState>();
		if (!ref_fleet.landed && !ref_fleet.inTransfer)
		{
			TIOrbitState ref_orbit = ref_fleet.location.ref_orbit;
			if (ref_orbit != null && ref_orbit.NewStationAllowed(this.GetTier(), null))
			{
				list.Add(ref_fleet.location.ref_orbit);
			}
		}
		return list;
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x00040AD4 File Offset: 0x0003ECD4
	public override bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost = null, Trajectory trajectory = null)
	{
		if (base.OnOperationConfirm(actorState, target, resourcesCost, trajectory))
		{
			target.ref_orbit.MarkPendingHab();
			return true;
		}
		return false;
	}

	// Token: 0x06000C93 RID: 3219 RVA: 0x00040AF4 File Offset: 0x0003ECF4
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		TIOrbitState ref_orbit = target.ref_orbit;
		TIHabState tihabState = GameStateManager.CreateNewGameState<TIHabState>();
		ref_orbit.FoundHab();
		tihabState.InitializeNewHab(ref_fleet.faction, ref_orbit, ref_fleet, this.GetTier(), 0f, this.AdditionalModules(ref_fleet.faction.IsAlienFaction));
		TINotificationQueueState.LogHabFounded(ref_fleet.faction, tihabState, ref_orbit);
		ref_fleet.ExpendSpecialModuleCapability(this.RequiredCapability(), false, this.DestroyShipOnExecute());
		FactionGoal_FoundHab factionGoal_FoundHab = ref_fleet.AssignedGoal() as FactionGoal_FoundHab;
		if (factionGoal_FoundHab == null)
		{
			return;
		}
		factionGoal_FoundHab.SetHab(tihabState);
	}
}
