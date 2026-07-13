using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002F6 RID: 758
public class DeployArmiesOperation : TIArmyOperationTemplate
{
	// Token: 0x17000179 RID: 377
	// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x0003ED45 File Offset: 0x0003CF45
	public override bool isConvenienceOperation
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000BC6 RID: 3014 RVA: 0x0003ED48 File Offset: 0x0003CF48
	public DeployArmiesOperation(bool allowJournies_ = false)
	{
		this.allowJournies = allowJournies_;
	}

	// Token: 0x06000BC7 RID: 3015 RVA: 0x0003ED57 File Offset: 0x0003CF57
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000BC8 RID: 3016 RVA: 0x0003ED5A File Offset: 0x0003CF5A
	public override int SortOrder()
	{
		return 0;
	}

	// Token: 0x06000BC9 RID: 3017 RVA: 0x0003ED5D File Offset: 0x0003CF5D
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Region);
	}

	// Token: 0x06000BCA RID: 3018 RVA: 0x0003ED69 File Offset: 0x0003CF69
	public override bool IsCombatOperation()
	{
		return false;
	}

	// Token: 0x06000BCB RID: 3019 RVA: 0x0003ED6C File Offset: 0x0003CF6C
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return this.GetPossibleTargets(actorState, null).Count > 0 && DeployArmiesOperation.GetEligibleArmies(actorState.ref_army).Count > 1;
	}

	// Token: 0x06000BCC RID: 3020 RVA: 0x0003ED93 File Offset: 0x0003CF93
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return actorState.ref_army.GetDeploymentToAdjacentRegionDuration_Days(target.ref_region);
	}

	// Token: 0x06000BCD RID: 3021 RVA: 0x0003EDA6 File Offset: 0x0003CFA6
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return DeployArmyOperation_OpenTarget.GetPossibleTargets(actorState, this.allowJournies);
	}

	// Token: 0x06000BCE RID: 3022 RVA: 0x0003EDB4 File Offset: 0x0003CFB4
	public static List<TIArmyState> GetEligibleArmies(TIArmyState army)
	{
		List<TIArmyState> enemyArmiesInRegion = army.GetEnemyArmiesInRegion();
		ArmySeaTransitStage seaTransitStage = army.SeaTransitStage();
		Func<TIArmyState, bool> OperationsAreEquivalent = delegate(TIArmyState otherArmy)
		{
			if (otherArmy.CurrentOperations().Count != army.CurrentOperations().Count)
			{
				return false;
			}
			if ((from x in otherArmy.CurrentOperations().Concat<OperationData>(army.CurrentOperations())
				select new ValueTuple<string, TIGameState, TIDateTime>(x.operationDataName, x.target, x.startDate)).Distinct<ValueTuple<string, TIGameState, TIDateTime>>().Count<ValueTuple<string, TIGameState, TIDateTime>>() != army.CurrentOperations().Count)
			{
				return false;
			}
			if (otherArmy.destinationQueue.Count != army.destinationQueue.Count)
			{
				return false;
			}
			for (int i = 0; i < army.destinationQueue.Count; i++)
			{
				if (army.destinationQueue[i] != otherArmy.destinationQueue[i])
				{
					return false;
				}
			}
			return true;
		};
		return (from x in army.ref_region.armies.Except<TIArmyState>(enemyArmiesInRegion)
			where x.faction == army.ref_faction && x.SeaTransitStage() == seaTransitStage && OperationsAreEquivalent(x)
			select x).ToList<TIArmyState>();
	}

	// Token: 0x06000BCF RID: 3023 RVA: 0x0003EE2C File Offset: 0x0003D02C
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		if (actor.isArmyState)
		{
			foreach (TIArmyState tiarmyState in (from x in DeployArmiesOperation.GetEligibleArmies(actor.ref_army)
				where this.allowJournies || TIArmyState.OneStepValidDestinationRegions(x, x.currentRegion, x.IsMoving).Contains(target)
				select x).ToList<TIArmyState>())
			{
				new DeployArmyOperation_OpenTarget(this.allowJournies).OnOperationConfirm(tiarmyState, target, null, null);
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000BD0 RID: 3024 RVA: 0x0003EECC File Offset: 0x0003D0CC
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
	}

	// Token: 0x04000E5F RID: 3679
	private readonly bool allowJournies;
}
