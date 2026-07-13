using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002F0 RID: 752
public interface IOperation
{
	// Token: 0x06000B6C RID: 2924
	string GetDisplayName();

	// Token: 0x06000B6D RID: 2925
	string GetDescription(TIGameState actorState = null, TIGameState targetState = null);

	// Token: 0x06000B6E RID: 2926
	int SortOrder();

	// Token: 0x06000B6F RID: 2927
	bool IsBlockingOperation();

	// Token: 0x06000B70 RID: 2928
	bool RequiresThrustProfile();

	// Token: 0x06000B71 RID: 2929
	bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null);

	// Token: 0x06000B72 RID: 2930
	bool ActorCanPerformOperation(TIGameState actorState, TIGameState targetState = null);

	// Token: 0x06000B73 RID: 2931
	List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null);

	// Token: 0x06000B74 RID: 2932
	Type GetTargetingMethod();

	// Token: 0x06000B75 RID: 2933
	string GetOperationIconImagePath_On();

	// Token: 0x06000B76 RID: 2934
	string GetOperationIconImagePath_Off();

	// Token: 0x06000B77 RID: 2935
	bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost = null, Trajectory trajectory = null);

	// Token: 0x06000B78 RID: 2936
	void OnOperationExecute(TIGameState actorState, TIGameState target);

	// Token: 0x06000B79 RID: 2937
	void OnOperationCancel(TIGameState actorState, TIGameState target, TIDateTime opCompleteDate);

	// Token: 0x06000B7A RID: 2938
	float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null);

	// Token: 0x06000B7B RID: 2939
	bool HasResourceCost();

	// Token: 0x06000B7C RID: 2940
	List<TIResourcesCost> ResourceCostOptions(TIFactionState faction, TIGameState target, TIGameState actor, bool checkCanAfford = true);

	// Token: 0x06000B7D RID: 2941
	TIOperationTemplate GetTemplate();

	// Token: 0x06000B7E RID: 2942
	OperationTiming GetOperationTiming();

	// Token: 0x06000B7F RID: 2943
	bool WarnTarget(TIGameState target);

	// Token: 0x06000B80 RID: 2944
	bool Repeatable();
}
