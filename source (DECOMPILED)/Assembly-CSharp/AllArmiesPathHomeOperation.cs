using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002FA RID: 762
public class AllArmiesPathHomeOperation : TIArmyOperationTemplate
{
	// Token: 0x06000BEE RID: 3054 RVA: 0x0003F308 File Offset: 0x0003D508
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000BEF RID: 3055 RVA: 0x0003F30B File Offset: 0x0003D50B
	public override int SortOrder()
	{
		return 1;
	}

	// Token: 0x06000BF0 RID: 3056 RVA: 0x0003F30E File Offset: 0x0003D50E
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Region);
	}

	// Token: 0x06000BF1 RID: 3057 RVA: 0x0003F31A File Offset: 0x0003D51A
	public override bool IsCombatOperation()
	{
		return false;
	}

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x0003F31D File Offset: 0x0003D51D
	public override bool isConvenienceOperation
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000BF3 RID: 3059 RVA: 0x0003F320 File Offset: 0x0003D520
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x06000BF4 RID: 3060 RVA: 0x0003F328 File Offset: 0x0003D528
	private List<TIArmyState> EligibleArmies(TIArmyState army)
	{
		List<TIArmyState> list = new List<TIArmyState>();
		DeployArmyOperation_TargetHome deployArmyOperation_TargetHome = new DeployArmyOperation_TargetHome();
		deployArmyOperation_TargetHome.SetJourneyMode(true);
		foreach (TIArmyState tiarmyState in army.currentRegion.armies)
		{
			if (tiarmyState.faction == army.faction && tiarmyState.currentOperations.Count == 0 && deployArmyOperation_TargetHome.ActorCanPerformOperation(tiarmyState, tiarmyState.homeRegion))
			{
				list.Add(tiarmyState);
			}
		}
		return list;
	}

	// Token: 0x06000BF5 RID: 3061 RVA: 0x0003F3C4 File Offset: 0x0003D5C4
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		List<TIArmyState> list = this.EligibleArmies(actorState.ref_army);
		return list.Count > 1 && list.Contains(actorState.ref_army);
	}

	// Token: 0x06000BF6 RID: 3062 RVA: 0x0003F3F5 File Offset: 0x0003D5F5
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return this.OpVisibleToActor(actorState, target);
	}

	// Token: 0x06000BF7 RID: 3063 RVA: 0x0003F400 File Offset: 0x0003D600
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		if (actorState.isArmyState && actorState.ref_army.homeRegion != null)
		{
			TIArmyState ref_army = actorState.ref_army;
			return new List<TIGameState> { ref_army.homeRegion.ref_gameState };
		}
		return new List<TIGameState>();
	}

	// Token: 0x06000BF8 RID: 3064 RVA: 0x0003F44C File Offset: 0x0003D64C
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		if (actorState.isArmyState)
		{
			DeployArmyOperation_OpenTarget deployArmyOperation_OpenTarget = new DeployArmyOperation_OpenTarget(false);
			deployArmyOperation_OpenTarget.SetJourneyMode(true);
			foreach (TIArmyState tiarmyState in this.EligibleArmies(actorState.ref_army))
			{
				if (deployArmyOperation_OpenTarget.ActorCanPerformOperation(tiarmyState, tiarmyState.homeRegion))
				{
					deployArmyOperation_OpenTarget.OnOperationConfirm(tiarmyState, tiarmyState.homeRegion, null, null);
				}
			}
		}
	}
}
