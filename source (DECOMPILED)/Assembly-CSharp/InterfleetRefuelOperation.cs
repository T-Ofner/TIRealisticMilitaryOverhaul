using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200032F RID: 815
public class InterfleetRefuelOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000DC6 RID: 3526 RVA: 0x0004603C File Offset: 0x0004423C
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000DC7 RID: 3527 RVA: 0x0004603F File Offset: 0x0004423F
	public override bool UpdatePropulsionOnComplete()
	{
		return true;
	}

	// Token: 0x06000DC8 RID: 3528 RVA: 0x00046042 File Offset: 0x00044242
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x00046045 File Offset: 0x00044245
	public override int SortOrder()
	{
		return 11;
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x00046049 File Offset: 0x00044249
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_SelfRefuel);
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x00046055 File Offset: 0x00044255
	public override bool HasResourceCost()
	{
		return true;
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x00046058 File Offset: 0x00044258
	public override bool UseResourceCostDuration()
	{
		return true;
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x0004605B File Offset: 0x0004425B
	public override bool CanCancel()
	{
		return true;
	}

	// Token: 0x06000DCE RID: 3534 RVA: 0x0004605E File Offset: 0x0004425E
	public override bool CancelUponCombat()
	{
		return true;
	}

	// Token: 0x06000DCF RID: 3535 RVA: 0x00046061 File Offset: 0x00044261
	public override bool MustAcceptCombat()
	{
		return true;
	}

	// Token: 0x06000DD0 RID: 3536 RVA: 0x00046064 File Offset: 0x00044264
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		bool flag = actorState.ref_fleet.transferAssigned && !actorState.ref_fleet.trajectory.involuntary;
		return actorState.ref_fleet.CanSharePropellant() && actorState.ref_fleet.currentOperations.Count == 0 && !flag && !actorState.ref_fleet.inCombatOrWaitingForCombat && base.ActorCanPerformOperation_PassInterruptCheck(actorState);
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x000460CD File Offset: 0x000442CD
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.CanSharePropellant();
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x000460DA File Offset: 0x000442DA
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000DD3 RID: 3539 RVA: 0x000460E8 File Offset: 0x000442E8
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return -1f;
	}

	// Token: 0x06000DD4 RID: 3540 RVA: 0x000460F0 File Offset: 0x000442F0
	public override void OnOperationCancel(TIGameState actorState, TIGameState target, TIDateTime opCompleteDate)
	{
		base.OnOperationCancel(actorState, target, opCompleteDate);
		actorState.ref_fleet.ships.ForEach(delegate(TISpaceShipState x)
		{
			x.plannedResupplyAndRepair.CancelResupply(actorState.ref_faction);
		});
	}

	// Token: 0x06000DD5 RID: 3541 RVA: 0x00046139 File Offset: 0x00044339
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		actorState.ref_fleet.ExecutePropellantSharingPlan();
		TINotificationQueueState.LogOurFleetRefueled(actorState.ref_fleet, true);
	}

	// Token: 0x06000DD6 RID: 3542 RVA: 0x00046152 File Offset: 0x00044352
	public static float GetRefuelDuration_days(List<PropellantSharingEvent> plan)
	{
		return plan.Sum<PropellantSharingEvent>((PropellantSharingEvent x) => x.amount_tons / 100f) * TemplateManager.global.daysToRefuelAPropellantTank;
	}
}
