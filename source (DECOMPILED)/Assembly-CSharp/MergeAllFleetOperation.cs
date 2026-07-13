using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200031C RID: 796
public class MergeAllFleetOperation : MergeFleetOperation
{
	// Token: 0x06000CF3 RID: 3315 RVA: 0x000418F8 File Offset: 0x0003FAF8
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Self);
	}

	// Token: 0x06000CF4 RID: 3316 RVA: 0x00041904 File Offset: 0x0003FB04
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return this.ActorCanPerformOperation(actorState, targetState) && base.GetPossibleTargets(actorState, null).Count > 1;
	}

	// Token: 0x06000CF5 RID: 3317 RVA: 0x00041922 File Offset: 0x0003FB22
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000CF6 RID: 3318 RVA: 0x00041930 File Offset: 0x0003FB30
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		List<TIGameState> possibleTargets = base.GetPossibleTargets(actorState, null);
		MergeFleetOperation mergeFleetOperation = new MergeFleetOperation();
		foreach (TIGameState tigameState in possibleTargets)
		{
			mergeFleetOperation.ExecuteOperation(actorState, tigameState);
		}
	}
}
