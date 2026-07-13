using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200034A RID: 842
public class NuclearWeaponsStrike : TINationOperationTemplate
{
	// Token: 0x06000EA7 RID: 3751 RVA: 0x00048B35 File Offset: 0x00046D35
	public override int SortOrder()
	{
		return 0;
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x00048B38 File Offset: 0x00046D38
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000EA9 RID: 3753 RVA: 0x00048B3B File Offset: 0x00046D3B
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000EAA RID: 3754 RVA: 0x00048B3E File Offset: 0x00046D3E
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return actorState.ref_nation.numNuclearWeapons > 0;
	}

	// Token: 0x06000EAB RID: 3755 RVA: 0x00048B4E File Offset: 0x00046D4E
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_nation.numNuclearWeapons > 0;
	}

	// Token: 0x06000EAC RID: 3756 RVA: 0x00048B5E File Offset: 0x00046D5E
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return actorState.ref_nation.NuclearWeaponsTargets(false).ConvertAll<TIGameState>((TIRegionState x) => x.ref_gameState);
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x00048B90 File Offset: 0x00046D90
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x00048B97 File Offset: 0x00046D97
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Region);
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x00048BA3 File Offset: 0x00046DA3
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x00048BA5 File Offset: 0x00046DA5
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		return true;
	}
}
