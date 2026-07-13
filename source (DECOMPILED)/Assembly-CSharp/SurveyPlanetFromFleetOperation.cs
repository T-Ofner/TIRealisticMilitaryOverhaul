using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000305 RID: 773
public class SurveyPlanetFromFleetOperation : TISpaceFleetOperationTemplate_Special
{
	// Token: 0x06000C72 RID: 3186 RVA: 0x00040723 File Offset: 0x0003E923
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x00040726 File Offset: 0x0003E926
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.Prospector };
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x00040735 File Offset: 0x0003E935
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return (float)(28 / actorState.ref_fleet.ShipsWithSpecialModuleRule(this.RequiredCapability()).Count);
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x00040751 File Offset: 0x0003E951
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_FleetDefaultTargetOnly);
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x0004075D File Offset: 0x0003E95D
	public override int SortOrder()
	{
		return 13;
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x00040761 File Offset: 0x0003E961
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x00040764 File Offset: 0x0003E964
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000C79 RID: 3193 RVA: 0x00040767 File Offset: 0x0003E967
	public override bool CancelUponCombat()
	{
		return true;
	}

	// Token: 0x06000C7A RID: 3194 RVA: 0x0004076A File Offset: 0x0003E96A
	public override bool CanCancel()
	{
		return true;
	}

	// Token: 0x06000C7B RID: 3195 RVA: 0x0004076D File Offset: 0x0003E96D
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.ShipsWithSpecialModuleRule(this.RequiredCapability()).Count > 0;
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x00040788 File Offset: 0x0003E988
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		TIFactionState faction = ref_fleet.faction;
		return !ref_fleet.transferAssigned && ref_fleet.location.isOrbitState && ref_fleet.ref_orbit.interfaceOrbit && ref_fleet.ref_orbit.barycenter.isSpaceBodyState && !ref_fleet.inCombatOrWaitingForCombat && base.ActorCanPerformOperation_PassInterruptCheck(actorState) && faction.CanProspectFromShip(ref_fleet.ref_orbit.barycenter.ref_spaceBody);
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x00040800 File Offset: 0x0003EA00
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		List<TIGameState> list = new List<TIGameState>();
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (!ref_fleet.transferAssigned && ref_fleet.location.isOrbitState && ref_fleet.ref_orbit.interfaceOrbit && ref_fleet.ref_orbit.barycenter.isSpaceBodyState)
		{
			TISpaceBodyState ref_spaceBody = ref_fleet.ref_orbit.ref_spaceBody;
			if (ref_fleet.faction.CanProspectFromShip(ref_spaceBody))
			{
				list.Add(ref_spaceBody);
			}
		}
		return list;
	}

	// Token: 0x06000C7E RID: 3198 RVA: 0x00040870 File Offset: 0x0003EA70
	public override bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost, Trajectory trajectory)
	{
		if (base.OnOperationConfirm(actorState, target, resourcesCost, trajectory))
		{
			GameControl.eventManager.TriggerEvent(new ProspectingBody(actorState.ref_faction, target.ref_spaceBody), null, new object[] { actorState.ref_faction, target.ref_spaceBody });
			TINotificationQueueState.LogScanningPlanet(actorState.ref_fleet, target.ref_spaceBody, this.GetDuration_days(actorState, target, trajectory));
			return true;
		}
		return false;
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x000408DC File Offset: 0x0003EADC
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		TISpaceBodyState ref_spaceBody = target.ref_spaceBody;
		ref_fleet.faction.ProspectSpaceBody(ref_spaceBody);
		TINotificationQueueState.LogScannedPlanet(ref_fleet, ref_spaceBody);
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x00040908 File Offset: 0x0003EB08
	public override List<Type> BreakthroughOps()
	{
		return new List<Type>
		{
			typeof(CancelFleetOperation),
			typeof(MergeFleetOperation)
		};
	}
}
