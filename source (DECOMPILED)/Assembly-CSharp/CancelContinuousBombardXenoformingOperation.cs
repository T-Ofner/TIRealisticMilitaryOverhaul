using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200032A RID: 810
public class CancelContinuousBombardXenoformingOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000D8C RID: 3468 RVA: 0x0004359A File Offset: 0x0004179A
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000D8D RID: 3469 RVA: 0x0004359D File Offset: 0x0004179D
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Self);
	}

	// Token: 0x06000D8E RID: 3470 RVA: 0x000435A9 File Offset: 0x000417A9
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return actorState.ref_fleet.huntingXenofauna;
	}

	// Token: 0x06000D8F RID: 3471 RVA: 0x000435B6 File Offset: 0x000417B6
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.huntingXenofauna;
	}

	// Token: 0x06000D90 RID: 3472 RVA: 0x000435C3 File Offset: 0x000417C3
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000D91 RID: 3473 RVA: 0x000435D1 File Offset: 0x000417D1
	public override int SortOrder()
	{
		return 15;
	}

	// Token: 0x06000D92 RID: 3474 RVA: 0x000435D5 File Offset: 0x000417D5
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x000435DC File Offset: 0x000417DC
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		actorState.ref_fleet.SetHuntingXenofauna(false, false);
	}
}
