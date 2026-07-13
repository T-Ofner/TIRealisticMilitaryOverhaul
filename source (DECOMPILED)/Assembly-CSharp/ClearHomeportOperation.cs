using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000331 RID: 817
public class ClearHomeportOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000DE3 RID: 3555 RVA: 0x0004639D File Offset: 0x0004459D
	public override bool IsBlockingOperation()
	{
		return false;
	}

	// Token: 0x06000DE4 RID: 3556 RVA: 0x000463A0 File Offset: 0x000445A0
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000DE5 RID: 3557 RVA: 0x000463A3 File Offset: 0x000445A3
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000DE6 RID: 3558 RVA: 0x000463A6 File Offset: 0x000445A6
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.homeport != null;
	}

	// Token: 0x06000DE7 RID: 3559 RVA: 0x000463B9 File Offset: 0x000445B9
	public override int SortOrder()
	{
		return 25;
	}

	// Token: 0x06000DE8 RID: 3560 RVA: 0x000463BD File Offset: 0x000445BD
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return actorState.ref_fleet.homeport != null;
	}

	// Token: 0x06000DE9 RID: 3561 RVA: 0x000463D0 File Offset: 0x000445D0
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x06000DEA RID: 3562 RVA: 0x000463D7 File Offset: 0x000445D7
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000DEB RID: 3563 RVA: 0x000463E5 File Offset: 0x000445E5
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Self);
	}

	// Token: 0x06000DEC RID: 3564 RVA: 0x000463F1 File Offset: 0x000445F1
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		actorState.ref_fleet.SetHomePort(null);
	}
}
