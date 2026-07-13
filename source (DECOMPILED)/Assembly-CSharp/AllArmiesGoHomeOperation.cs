using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002F8 RID: 760
public class AllArmiesGoHomeOperation : TIArmyOperationTemplate
{
	// Token: 0x06000BDB RID: 3035 RVA: 0x0003F031 File Offset: 0x0003D231
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000BDC RID: 3036 RVA: 0x0003F034 File Offset: 0x0003D234
	public override int SortOrder()
	{
		return 1;
	}

	// Token: 0x06000BDD RID: 3037 RVA: 0x0003F037 File Offset: 0x0003D237
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Region);
	}

	// Token: 0x06000BDE RID: 3038 RVA: 0x0003F043 File Offset: 0x0003D243
	public override bool IsCombatOperation()
	{
		return false;
	}

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x06000BDF RID: 3039 RVA: 0x0003F046 File Offset: 0x0003D246
	public override bool isConvenienceOperation
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000BE0 RID: 3040 RVA: 0x0003F049 File Offset: 0x0003D249
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x06000BE1 RID: 3041 RVA: 0x0003F050 File Offset: 0x0003D250
	private List<TIArmyState> EligibleArmies(TIArmyState army)
	{
		List<TIArmyState> list = new List<TIArmyState>();
		ArmyGoHomeOperation armyGoHomeOperation = new ArmyGoHomeOperation();
		foreach (TIArmyState tiarmyState in army.currentRegion.armies)
		{
			if (tiarmyState.faction == army.faction && armyGoHomeOperation.ActorCanPerformOperation(army, null))
			{
				list.Add(tiarmyState);
			}
		}
		return list;
	}

	// Token: 0x06000BE2 RID: 3042 RVA: 0x0003F0D4 File Offset: 0x0003D2D4
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		List<TIArmyState> list = this.EligibleArmies(actorState.ref_army);
		return list.Count > 1 && list.Contains(actorState.ref_army);
	}

	// Token: 0x06000BE3 RID: 3043 RVA: 0x0003F105 File Offset: 0x0003D305
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return this.OpVisibleToActor(actorState, target);
	}

	// Token: 0x06000BE4 RID: 3044 RVA: 0x0003F110 File Offset: 0x0003D310
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		if (actorState.isArmyState && actorState.ref_army.homeRegion != null)
		{
			TIArmyState ref_army = actorState.ref_army;
			return new List<TIGameState> { ref_army.homeRegion.ref_gameState };
		}
		return new List<TIGameState>();
	}

	// Token: 0x06000BE5 RID: 3045 RVA: 0x0003F15C File Offset: 0x0003D35C
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		if (actorState.isArmyState)
		{
			ArmyGoHomeOperation armyGoHomeOperation = new ArmyGoHomeOperation();
			foreach (TIArmyState tiarmyState in this.EligibleArmies(actorState.ref_army))
			{
				if (armyGoHomeOperation.ActorCanPerformOperation(tiarmyState, tiarmyState.homeRegion))
				{
					armyGoHomeOperation.OnOperationConfirm(tiarmyState, tiarmyState.homeRegion, null, null);
				}
			}
		}
	}
}
