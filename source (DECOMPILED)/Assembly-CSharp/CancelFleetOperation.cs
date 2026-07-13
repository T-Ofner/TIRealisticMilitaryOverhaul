using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000302 RID: 770
public class CancelFleetOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000C56 RID: 3158 RVA: 0x000402F4 File Offset: 0x0003E4F4
	public override int SortOrder()
	{
		return 99;
	}

	// Token: 0x06000C57 RID: 3159 RVA: 0x000402F8 File Offset: 0x0003E4F8
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.CurrentOperations().Any<OperationData>((OperationData x) => (x.operation as TISpaceFleetOperationTemplate).CanCancel());
	}

	// Token: 0x06000C58 RID: 3160 RVA: 0x00040329 File Offset: 0x0003E529
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return this.OpVisibleToActor(actorState, target);
	}

	// Token: 0x06000C59 RID: 3161 RVA: 0x00040333 File Offset: 0x0003E533
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		return true;
	}

	// Token: 0x06000C5A RID: 3162 RVA: 0x00040338 File Offset: 0x0003E538
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		foreach (OperationData operationData in actorState.ref_fleet.CurrentOperations())
		{
			if ((operationData.operation as TISpaceFleetOperationTemplate).CanCancel())
			{
				actorState.ref_fleet.CancelOperation(operationData);
			}
		}
	}

	// Token: 0x06000C5B RID: 3163 RVA: 0x000403A8 File Offset: 0x0003E5A8
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000C5C RID: 3164 RVA: 0x000403AB File Offset: 0x0003E5AB
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Self);
	}

	// Token: 0x06000C5D RID: 3165 RVA: 0x000403B7 File Offset: 0x0003E5B7
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x06000C5E RID: 3166 RVA: 0x000403BE File Offset: 0x0003E5BE
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}
}
