using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002FC RID: 764
public class SetHuntXenoformingOperation : TIArmyOperationTemplate
{
	// Token: 0x06000C0A RID: 3082 RVA: 0x0003F725 File Offset: 0x0003D925
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x0003F728 File Offset: 0x0003D928
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Self);
	}

	// Token: 0x06000C0C RID: 3084 RVA: 0x0003F734 File Offset: 0x0003D934
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return base.ActorCanPerformOperation(actorState, target) && this.OpVisibleToActor(actorState, null) && actorState.ref_army.CanTakeOffensiveAction;
	}

	// Token: 0x06000C0D RID: 3085 RVA: 0x0003F757 File Offset: 0x0003D957
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_army.HumanArmy && (actorState.ref_faction.MilestoneCompleted(CampaignMilestone.DetectXenoforming) || actorState.ref_faction.MilestoneCompleted(CampaignMilestone.AlienMegafaunaSpawns)) && !actorState.ref_army.huntingXenofauna;
	}

	// Token: 0x06000C0E RID: 3086 RVA: 0x0003F794 File Offset: 0x0003D994
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x0003F7A2 File Offset: 0x0003D9A2
	public override int SortOrder()
	{
		return 12;
	}

	// Token: 0x06000C10 RID: 3088 RVA: 0x0003F7A6 File Offset: 0x0003D9A6
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x06000C11 RID: 3089 RVA: 0x0003F7AD File Offset: 0x0003D9AD
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		actorState.ref_army.SetHuntingXenofauna(true);
	}

	// Token: 0x1700017D RID: 381
	// (get) Token: 0x06000C12 RID: 3090 RVA: 0x0003F7BB File Offset: 0x0003D9BB
	public override bool isConvenienceOperation
	{
		get
		{
			return true;
		}
	}
}
