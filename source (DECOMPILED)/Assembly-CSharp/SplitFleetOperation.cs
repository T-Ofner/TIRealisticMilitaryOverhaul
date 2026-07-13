using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200031D RID: 797
public class SplitFleetOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000CF8 RID: 3320 RVA: 0x00041994 File Offset: 0x0003FB94
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000CF9 RID: 3321 RVA: 0x00041997 File Offset: 0x0003FB97
	public override int SortOrder()
	{
		return 7;
	}

	// Token: 0x06000CFA RID: 3322 RVA: 0x0004199A File Offset: 0x0003FB9A
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000CFB RID: 3323 RVA: 0x0004199D File Offset: 0x0003FB9D
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000CFC RID: 3324 RVA: 0x000419A0 File Offset: 0x0003FBA0
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.ships.Count > 1;
	}

	// Token: 0x06000CFD RID: 3325 RVA: 0x000419B5 File Offset: 0x0003FBB5
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return -1f;
	}

	// Token: 0x06000CFE RID: 3326 RVA: 0x000419BC File Offset: 0x0003FBBC
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return actorState.ref_fleet.ships.Count > 1 && base.ActorCanPerformOperation_PassInterruptCheck(actorState) && actorState.ref_fleet.mayLegallyStartATransfer && !actorState.ref_fleet.inCombatOrWaitingForCombat && SplitFleetOperation.EligibleShips(actorState.ref_fleet).Count > 0 && (!actorState.ref_fleet.landed || !actorState.ref_fleet.underBombardment);
	}

	// Token: 0x06000CFF RID: 3327 RVA: 0x00041A31 File Offset: 0x0003FC31
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Ships);
	}

	// Token: 0x06000D00 RID: 3328 RVA: 0x00041A3D File Offset: 0x0003FC3D
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000D01 RID: 3329 RVA: 0x00041A4B File Offset: 0x0003FC4B
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
	}

	// Token: 0x06000D02 RID: 3330 RVA: 0x00041A4D File Offset: 0x0003FC4D
	public override bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost = null, Trajectory trajectory = null)
	{
		return target != null && target.ref_fleet.ships.Count > 0;
	}

	// Token: 0x06000D03 RID: 3331 RVA: 0x00041A70 File Offset: 0x0003FC70
	public static List<TISpaceShipState> EligibleShips(TISpaceFleetState fleet)
	{
		IEnumerable<OperationData> enumerable = fleet.CurrentOperations();
		List<TISpaceShipState> list = new List<TISpaceShipState>(fleet.ships);
		if (enumerable.Any<OperationData>((OperationData x) => x.operation.GetType() == typeof(ResupplyOperation) || x.operation.GetType() == typeof(RepairFleetOperation) || x.operation.GetType() == typeof(ResupplyAndRepairOperation)))
		{
			list.RemoveAll((TISpaceShipState x) => x.plannedResupplyAndRepair.active);
		}
		return list;
	}

	// Token: 0x06000D04 RID: 3332 RVA: 0x00041ADC File Offset: 0x0003FCDC
	public static TISpaceFleetState BuildFleetFromSelectedTargets(TISpaceFleetState originFleet, List<TISpaceShipState> shipsToTransfer, FactionGoal_Fleet goal = null)
	{
		TISpaceFleetState tispaceFleetState = TISpaceFleetState.CreateAtRunTime(originFleet.faction, shipsToTransfer, originFleet, originFleet, goal, false, false, null);
		originFleet.AddFleetLog("Split");
		return tispaceFleetState;
	}
}
