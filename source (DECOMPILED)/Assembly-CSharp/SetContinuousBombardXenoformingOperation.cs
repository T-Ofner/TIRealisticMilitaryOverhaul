using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000329 RID: 809
public class SetContinuousBombardXenoformingOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000D83 RID: 3459 RVA: 0x00043519 File Offset: 0x00041719
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000D84 RID: 3460 RVA: 0x0004351C File Offset: 0x0004171C
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Self);
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x00043528 File Offset: 0x00041728
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return base.ActorCanPerformOperation(actorState, target) && this.OpVisibleToActor(actorState, null);
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x0004353E File Offset: 0x0004173E
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return !actorState.ref_fleet.dockedOrLanded && actorState.ref_fleet.CanHuntXenofauna() && !actorState.ref_fleet.huntingXenofauna;
	}

	// Token: 0x06000D87 RID: 3463 RVA: 0x0004356A File Offset: 0x0004176A
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x00043578 File Offset: 0x00041778
	public override int SortOrder()
	{
		return 15;
	}

	// Token: 0x06000D89 RID: 3465 RVA: 0x0004357C File Offset: 0x0004177C
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x06000D8A RID: 3466 RVA: 0x00043583 File Offset: 0x00041783
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		actorState.ref_fleet.SetHuntingXenofauna(true, false);
	}
}
