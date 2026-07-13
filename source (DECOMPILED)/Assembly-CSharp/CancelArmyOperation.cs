using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002F3 RID: 755
public class CancelArmyOperation : TIArmyOperationTemplate
{
	// Token: 0x06000BAA RID: 2986 RVA: 0x0003E898 File Offset: 0x0003CA98
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x0003E89B File Offset: 0x0003CA9B
	public override int SortOrder()
	{
		return 9;
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x0003E89F File Offset: 0x0003CA9F
	public override bool IsCombatOperation()
	{
		return false;
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x0003E8A2 File Offset: 0x0003CAA2
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_army.CurrentOperations().Count > 0;
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x0003E8B7 File Offset: 0x0003CAB7
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return actorState.ref_army.CurrentOperations().Count > 0 && actorState.ref_army.SeaTransitStage() != ArmySeaTransitStage.Sea_DestinationRegion;
	}

	// Token: 0x06000BAF RID: 2991 RVA: 0x0003E8DF File Offset: 0x0003CADF
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return -1f;
	}

	// Token: 0x06000BB0 RID: 2992 RVA: 0x0003E8E6 File Offset: 0x0003CAE6
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Self);
	}

	// Token: 0x06000BB1 RID: 2993 RVA: 0x0003E8F2 File Offset: 0x0003CAF2
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000BB2 RID: 2994 RVA: 0x0003E900 File Offset: 0x0003CB00
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		TIArmyState ref_army = actorState.ref_army;
		if (ref_army.SeaTransitStage() != ArmySeaTransitStage.None)
		{
			ref_army.CancelSeaTransit();
		}
		ref_army.ClearOperations();
		ref_army.SetArmyDataDirty();
		GameControl.eventManager.TriggerEvent(new ArmyArrivesInRegion(ref_army, ref_army.currentRegion), null, new object[] { ref_army, ref_army.currentRegion });
	}
}
