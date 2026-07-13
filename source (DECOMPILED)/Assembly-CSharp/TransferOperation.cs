using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000303 RID: 771
public class TransferOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000C60 RID: 3168 RVA: 0x000403D4 File Offset: 0x0003E5D4
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000C61 RID: 3169 RVA: 0x000403D7 File Offset: 0x0003E5D7
	public override int SortOrder()
	{
		return 1;
	}

	// Token: 0x06000C62 RID: 3170 RVA: 0x000403DA File Offset: 0x0003E5DA
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return true;
	}

	// Token: 0x06000C63 RID: 3171 RVA: 0x000403DD File Offset: 0x0003E5DD
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000C64 RID: 3172 RVA: 0x000403E0 File Offset: 0x0003E5E0
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState targetState = null)
	{
		if (base.ActorCanPerformOperation_PassInterruptCheck(actorState) && (actorState.ref_faction.player.isAI || base.ActorCanPerformOperation(actorState, targetState)))
		{
			TISpaceFleetState ref_fleet = actorState.ref_fleet;
			return ref_fleet.mayLegallyStartATransfer && ref_fleet.isCapableOfTransfering && !ref_fleet.landed && !ref_fleet.inCombatOrWaitingForCombat;
		}
		return false;
	}

	// Token: 0x06000C65 RID: 3173 RVA: 0x0004043E File Offset: 0x0003E63E
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_FleetDestination);
	}

	// Token: 0x06000C66 RID: 3174 RVA: 0x0004044A File Offset: 0x0003E64A
	public override bool RequiresThrustProfile()
	{
		return true;
	}

	// Token: 0x06000C67 RID: 3175 RVA: 0x0004044D File Offset: 0x0003E64D
	public override bool UseAbsoluteCompletionDateFromTrajectory()
	{
		return true;
	}

	// Token: 0x06000C68 RID: 3176 RVA: 0x00040450 File Offset: 0x0003E650
	public bool ValidTransferDestinationForFleet(TISpaceFleetState fleet, TIGameState dest)
	{
		if (dest.isOrbitState)
		{
			return fleet.faction.CanTargetOrbit(dest.ref_orbit) && (fleet.orbitState != dest || fleet.dockedAtStation || fleet.mayLegallyStartATransfer);
		}
		if (dest.isSpaceFleetState && fleet != dest && (!dest.ref_fleet.dockedAtStation || !fleet.dockedAtStation || dest.ref_fleet.dockedLocation != fleet.dockedLocation))
		{
			return fleet.faction.CanTargetFleet(dest.ref_fleet);
		}
		return dest.isHabState && (!fleet.dockedAtStation || fleet.dockedLocation != dest) && fleet.faction.CanTargetStation(dest.ref_hab);
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x0004051C File Offset: 0x0003E71C
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		List<TIGameState> list = new List<TIGameState>();
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		TIFactionState faction = ref_fleet.faction;
		list.AddRange(faction.TargetableOrbitsForNavigation);
		if (!ref_fleet.dockedOrLanded && !ref_fleet.mayLegallyStartATransfer)
		{
			list.Remove(ref_fleet.orbitState);
		}
		list.AddRange(faction.TargetableFleets.Where<TISpaceFleetState>((TISpaceFleetState x) => !x.landed));
		list.Remove(ref_fleet);
		list.AddRange(faction.TargetableStations);
		if (ref_fleet.dockedOrLanded)
		{
			list.Remove(ref_fleet.dockedLocation);
			if (ref_fleet.dockedLocation.isHabState && ref_fleet.dockedLocation.ref_hab.IsStation)
			{
				list.Remove(ref_fleet.dockedLocation.ref_hab.ref_orbit);
				foreach (TISpaceFleetState tispaceFleetState in ref_fleet.dockedLocation.ref_hab.dockedFleets)
				{
					list.Remove(tispaceFleetState);
				}
			}
		}
		return list;
	}

	// Token: 0x06000C6A RID: 3178 RVA: 0x0004064C File Offset: 0x0003E84C
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory selectedTrajectory)
	{
		return (float)selectedTrajectory.launchTime.DifferenceInDays(selectedTrajectory.assignedTime);
	}

	// Token: 0x06000C6B RID: 3179 RVA: 0x00040660 File Offset: 0x0003E860
	public override bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost, Trajectory trajectory)
	{
		actorState.ref_fleet.AssignTrajectory(trajectory);
		bool flag = base.OnOperationConfirm(actorState, target, resourcesCost, trajectory);
		if (flag)
		{
			actorState.ref_faction.LogTransfer(trajectory);
		}
		return flag;
	}

	// Token: 0x06000C6C RID: 3180 RVA: 0x0004068C File Offset: 0x0003E88C
	public override void OnOperationCancel(TIGameState actorState, TIGameState target, TIDateTime opCompleteDate)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (!ref_fleet.transferAssigned || !ref_fleet.trajectory.launched)
		{
			base.OnOperationCancel(actorState, target, opCompleteDate);
			ref_fleet.AbortTransfer(-1, null, false);
		}
	}

	// Token: 0x06000C6D RID: 3181 RVA: 0x000406C8 File Offset: 0x0003E8C8
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (ref_fleet.transferAssigned)
		{
			ref_fleet.LaunchFleet(true);
			Trajectory trajectory = ref_fleet.trajectory;
			if (trajectory != null && trajectory.launched)
			{
				ref_fleet.GlobalCheckNotifyFleetLaunch();
			}
			ref_fleet.AddFleetLog("TransferLaunch");
		}
	}

	// Token: 0x06000C6E RID: 3182 RVA: 0x00040710 File Offset: 0x0003E910
	public override bool CanCancel()
	{
		return true;
	}
}
