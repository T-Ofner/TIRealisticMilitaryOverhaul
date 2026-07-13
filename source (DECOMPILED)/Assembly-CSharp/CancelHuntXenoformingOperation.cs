using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002FD RID: 765
public class CancelHuntXenoformingOperation : TIArmyOperationTemplate
{
	// Token: 0x06000C14 RID: 3092 RVA: 0x0003F7C6 File Offset: 0x0003D9C6
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000C15 RID: 3093 RVA: 0x0003F7C9 File Offset: 0x0003D9C9
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Self);
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x0003F7D5 File Offset: 0x0003D9D5
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return actorState.ref_army.huntingXenofauna;
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x0003F7E2 File Offset: 0x0003D9E2
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_army.huntingXenofauna;
	}

	// Token: 0x06000C18 RID: 3096 RVA: 0x0003F7EF File Offset: 0x0003D9EF
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000C19 RID: 3097 RVA: 0x0003F7FD File Offset: 0x0003D9FD
	public override int SortOrder()
	{
		return 12;
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x0003F801 File Offset: 0x0003DA01
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x06000C1B RID: 3099 RVA: 0x0003F808 File Offset: 0x0003DA08
	public override bool isConvenienceOperation
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000C1C RID: 3100 RVA: 0x0003F80B File Offset: 0x0003DA0B
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		actorState.ref_army.SetHuntingXenofauna(false);
	}
}
