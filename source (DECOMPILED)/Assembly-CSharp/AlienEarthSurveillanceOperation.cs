using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000320 RID: 800
public class AlienEarthSurveillanceOperation : TISpaceFleetOperationTemplate_Special
{
	// Token: 0x06000D23 RID: 3363 RVA: 0x00042034 File Offset: 0x00040234
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000D24 RID: 3364 RVA: 0x00042037 File Offset: 0x00040237
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.Surveillance };
	}

	// Token: 0x06000D25 RID: 3365 RVA: 0x00042046 File Offset: 0x00040246
	public override int SortOrder()
	{
		return 3;
	}

	// Token: 0x06000D26 RID: 3366 RVA: 0x00042049 File Offset: 0x00040249
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000D27 RID: 3367 RVA: 0x0004204C File Offset: 0x0004024C
	public override bool isAlien()
	{
		return true;
	}

	// Token: 0x06000D28 RID: 3368 RVA: 0x0004204F File Offset: 0x0004024F
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000D29 RID: 3369 RVA: 0x00042052 File Offset: 0x00040252
	public override bool CancelUponCombat()
	{
		return true;
	}

	// Token: 0x06000D2A RID: 3370 RVA: 0x00042055 File Offset: 0x00040255
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000D2B RID: 3371 RVA: 0x00042063 File Offset: 0x00040263
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.ShipsWithSpecialModuleRule(this.RequiredCapability()).Count > 0;
	}

	// Token: 0x06000D2C RID: 3372 RVA: 0x00042080 File Offset: 0x00040280
	private bool CanSurveil(TIGameState actorState)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		return !ref_fleet.transferAssigned && !ref_fleet.inCombatOrWaitingForCombat && ref_fleet.orbitState.interfaceOrbit && ref_fleet.orbitState.barycenter.isEarth && ref_fleet.ShipsWithSpecialModuleRule(this.RequiredCapability()).Count > 0;
	}

	// Token: 0x06000D2D RID: 3373 RVA: 0x000420D9 File Offset: 0x000402D9
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return this.CanSurveil(actorState) && base.ActorCanPerformOperation_PassInterruptCheck(actorState);
	}

	// Token: 0x06000D2E RID: 3374 RVA: 0x000420ED File Offset: 0x000402ED
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 192f;
	}

	// Token: 0x06000D2F RID: 3375 RVA: 0x000420F4 File Offset: 0x000402F4
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Self);
	}

	// Token: 0x06000D30 RID: 3376 RVA: 0x00042100 File Offset: 0x00040300
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		if (this.CanSurveil(actorState))
		{
			int count = actorState.ref_fleet.ShipsWithSpecialModuleRule(this.RequiredCapability()).Count;
			foreach (TIRegionState tiregionState in GameStateManager.AllRegions())
			{
				if (TIUtilities.RandomFloatValue() < tiregionState.populationInMillions / 10f)
				{
					tiregionState.ConductAbductions(actorState.ref_faction, count);
				}
			}
			actorState.ref_fleet.ExpendSpecialModuleCapability(this.RequiredCapability(), false, false);
		}
	}

	// Token: 0x06000D31 RID: 3377 RVA: 0x00042178 File Offset: 0x00040378
	public override List<Type> BreakthroughOps()
	{
		return new List<Type>
		{
			typeof(CancelFleetOperation),
			typeof(MergeFleetOperation)
		};
	}
}
