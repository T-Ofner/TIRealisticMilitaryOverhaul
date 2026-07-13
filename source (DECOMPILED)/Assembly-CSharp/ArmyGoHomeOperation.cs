using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002F7 RID: 759
public class ArmyGoHomeOperation : TIArmyOperationTemplate
{
	// Token: 0x06000BD1 RID: 3025 RVA: 0x0003EECE File Offset: 0x0003D0CE
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000BD2 RID: 3026 RVA: 0x0003EED1 File Offset: 0x0003D0D1
	public override int SortOrder()
	{
		return 1;
	}

	// Token: 0x06000BD3 RID: 3027 RVA: 0x0003EED4 File Offset: 0x0003D0D4
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Region);
	}

	// Token: 0x06000BD4 RID: 3028 RVA: 0x0003EEE0 File Offset: 0x0003D0E0
	public override bool IsCombatOperation()
	{
		return false;
	}

	// Token: 0x06000BD5 RID: 3029 RVA: 0x0003EEE3 File Offset: 0x0003D0E3
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 45f;
	}

	// Token: 0x06000BD6 RID: 3030 RVA: 0x0003EEEC File Offset: 0x0003D0EC
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_army.armyType == ArmyType.Human && actorState.ref_army.currentRegion != actorState.ref_army.homeRegion && !actorState.ref_army.atSea && !actorState.ref_army.CanGetTo(actorState.ref_army.homeRegion, null, null, null);
	}

	// Token: 0x06000BD7 RID: 3031 RVA: 0x0003EF4E File Offset: 0x0003D14E
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		if (this.OpVisibleToActor(actorState, target) && actorState.ref_army.CurrentOperations().Count == 0)
		{
			TINationState homeNation = actorState.ref_army.homeNation;
			return homeNation != null && homeNation.wars.Count == 0;
		}
		return false;
	}

	// Token: 0x06000BD8 RID: 3032 RVA: 0x0003EF8C File Offset: 0x0003D18C
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		if (actorState.isArmyState && actorState.ref_army.homeRegion != null)
		{
			TIArmyState ref_army = actorState.ref_army;
			return new List<TIGameState> { ref_army.homeRegion.ref_gameState };
		}
		return new List<TIGameState>();
	}

	// Token: 0x06000BD9 RID: 3033 RVA: 0x0003EFD8 File Offset: 0x0003D1D8
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		TIArmyState ref_army = actorState.ref_army;
		TIRegionState ref_region = target.ref_region;
		if (actorState.ref_army.homeNation.wars.Count == 0)
		{
			ref_army.MoveArmyToRegion(ref_region, false);
			TINotificationQueueState.LogArmyArrivesInRegion(ref_army, ref_army.currentRegion);
		}
		ref_army.homeNation.SetArmyAccessibilityDirty();
	}
}
