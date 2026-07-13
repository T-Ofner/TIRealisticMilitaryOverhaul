using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000321 RID: 801
public class AlienCrashdownOperation : TISpaceFleetOperationTemplate_Special
{
	// Token: 0x06000D33 RID: 3379 RVA: 0x000421A7 File Offset: 0x000403A7
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000D34 RID: 3380 RVA: 0x000421AA File Offset: 0x000403AA
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.Crashdown };
	}

	// Token: 0x06000D35 RID: 3381 RVA: 0x000421B9 File Offset: 0x000403B9
	public override int SortOrder()
	{
		return 3;
	}

	// Token: 0x06000D36 RID: 3382 RVA: 0x000421BC File Offset: 0x000403BC
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000D37 RID: 3383 RVA: 0x000421BF File Offset: 0x000403BF
	public override bool isAlien()
	{
		return true;
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x000421C2 File Offset: 0x000403C2
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000D39 RID: 3385 RVA: 0x000421C5 File Offset: 0x000403C5
	public override bool CancelUponCombat()
	{
		return true;
	}

	// Token: 0x06000D3A RID: 3386 RVA: 0x000421C8 File Offset: 0x000403C8
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.ShipsWithSpecialModuleRule(this.RequiredCapability()).Count > 0;
	}

	// Token: 0x06000D3B RID: 3387 RVA: 0x000421E4 File Offset: 0x000403E4
	public bool CanCrashdown(TIGameState actorState)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (!ref_fleet.transferAssigned && !ref_fleet.inCombatOrWaitingForCombat && ref_fleet.orbitState.interfaceOrbit && ref_fleet.orbitState.barycenter.isEarth)
		{
			return ref_fleet.ships.Where<TISpaceShipState>((TISpaceShipState ship) => ship.crashdownEligible).Any<TISpaceShipState>();
		}
		return false;
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x00042258 File Offset: 0x00040458
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return this.CanCrashdown(actorState) && base.ActorCanPerformOperation_PassInterruptCheck(actorState);
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x0004226C File Offset: 0x0004046C
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0.75f;
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x00042273 File Offset: 0x00040473
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Region);
	}

	// Token: 0x06000D3F RID: 3391 RVA: 0x00042280 File Offset: 0x00040480
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		List<TIGameState> list = new List<TIGameState>();
		List<TIFactionIdeologyTemplate> list2 = (from x in GameStateManager.AllFactions()
			where x.ideology.proAlien
			select x into y
			select y.ideology).ToList<TIFactionIdeologyTemplate>();
		foreach (TIRegionState tiregionState in GameStateManager.AllRegions())
		{
			TIFactionState executiveFaction = tiregionState.nation.executiveFaction;
			if (!tiregionState.antiSpaceDefenses || (!(executiveFaction == null) && list2.Contains(executiveFaction.ideology)))
			{
				list.Add(tiregionState);
			}
		}
		return list;
	}

	// Token: 0x06000D40 RID: 3392 RVA: 0x00042338 File Offset: 0x00040538
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		if (this.CanCrashdown(actorState))
		{
			TIRegionState ref_region = target.ref_region;
			TISpaceFleetState ref_fleet = actorState.ref_fleet;
			List<TISpaceShipState> list = new List<TISpaceShipState>();
			bool flag = false;
			foreach (TISpaceShipState tispaceShipState in ref_fleet.ships.Where<TISpaceShipState>((TISpaceShipState ship) => ship.crashdownEligible))
			{
				foreach (TICouncilorState ticouncilorState in tispaceShipState.councilorPassengers)
				{
					flag = true;
					ticouncilorState.SetLocation(target);
					foreach (TIOrgState tiorgState in ticouncilorState.orgs)
					{
						if (tiorgState.templateName == TemplateManager.global.alienShockTroopOrgDataName)
						{
							tiorgState.SetHomeRegion(ref_region);
						}
					}
					list.Add(tispaceShipState);
				}
			}
			if (flag)
			{
				ref_region.alienCrashdown.TriggerCrashdown();
				foreach (TISpaceShipState tispaceShipState2 in list)
				{
					tispaceShipState2.DestroyShip(false, null);
				}
			}
		}
	}
}
