using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000338 RID: 824
public class LaunchSTOInterceptorsOperation : TISpaceBodyOperationTemplate
{
	// Token: 0x06000E2F RID: 3631 RVA: 0x00047489 File Offset: 0x00045689
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000E30 RID: 3632 RVA: 0x0004748C File Offset: 0x0004568C
	public override int SortOrder()
	{
		return -1;
	}

	// Token: 0x06000E31 RID: 3633 RVA: 0x00047490 File Offset: 0x00045690
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		if (target != null && target.isSpaceBodyState && target.ref_spaceBody.isEarth && actorState.ref_faction.CanLaunchSTOFighters)
		{
			return GameStateManager.IterateByClass<TISpaceCombatState>(false).None<TISpaceCombatState>((TISpaceCombatState x) => x.active);
		}
		return false;
	}

	// Token: 0x06000E32 RID: 3634 RVA: 0x000474F4 File Offset: 0x000456F4
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return this.ActorCanPerformOperation(actorState, targetState) && actorState.ref_faction.GetCurrentResourceAmount(FactionResource.Boost) >= actorState.ref_faction.cachedSTOFighterMinimumBoost && !GameControl.spaceCombat.HasActiveState();
	}

	// Token: 0x06000E33 RID: 3635 RVA: 0x00047528 File Offset: 0x00045728
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return actorState.ref_faction.TargetsForSTOFighters.ConvertAll<TIGameState>((TISpaceAssetState x) => x.ref_gameState);
	}

	// Token: 0x06000E34 RID: 3636 RVA: 0x00047559 File Offset: 0x00045759
	public override bool HasResourceCost()
	{
		return false;
	}

	// Token: 0x06000E35 RID: 3637 RVA: 0x0004755C File Offset: 0x0004575C
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_FleetHab);
	}

	// Token: 0x06000E36 RID: 3638 RVA: 0x00047568 File Offset: 0x00045768
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x06000E37 RID: 3639 RVA: 0x0004756F File Offset: 0x0004576F
	public override bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost = null, Trajectory trajectory = null)
	{
		return base.OnOperationConfirm(actorState, target, resourcesCost, trajectory);
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x0004757C File Offset: 0x0004577C
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		return true;
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x00047580 File Offset: 0x00045780
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState dummyFleet = TISpaceFleetState.CreateAtRunTime(actorState.ref_faction, new List<TISpaceShipState>(), target.ref_orbit, null, null, false, true, null);
		dummyFleet.dummyFleet = true;
		GameStateManager.AllFactions().ToList<TIFactionState>().ForEach(delegate(TIFactionState x)
		{
			dummyFleet.ForceDisplayName(x, Loc.T("LaunchSTOInterceptorsOperation.dummyFleetName", new object[] { actorState.ref_faction.adjective }));
		});
		dummyFleet.InitiateCombat(target.ref_fleet, target.ref_hab, true);
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x00047600 File Offset: 0x00045800
	public override string GetDescription(TIGameState actorState = null, TIGameState target = null)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[]
		{
			actorState.ref_faction.cachedSTOFighterMinimumBoost.ToString("N1"),
			TemplateManager.global.boostInlineSpritePath
		});
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x0004765C File Offset: 0x0004585C
	public override bool WarnTarget(TIGameState target)
	{
		return target.isHabState && target.ref_hab.AtrocitiesFromDestruction() > 0;
	}
}
