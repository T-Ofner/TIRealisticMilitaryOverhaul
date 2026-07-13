using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200031F RID: 799
public class AlienLandArmyOperation : TISpaceFleetOperationTemplate_Special
{
	// Token: 0x06000D13 RID: 3347 RVA: 0x00041DD3 File Offset: 0x0003FFD3
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000D14 RID: 3348 RVA: 0x00041DD6 File Offset: 0x0003FFD6
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.LandArmy };
	}

	// Token: 0x06000D15 RID: 3349 RVA: 0x00041DE5 File Offset: 0x0003FFE5
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000D16 RID: 3350 RVA: 0x00041DE8 File Offset: 0x0003FFE8
	public override bool isAlien()
	{
		return true;
	}

	// Token: 0x06000D17 RID: 3351 RVA: 0x00041DEB File Offset: 0x0003FFEB
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000D18 RID: 3352 RVA: 0x00041DEE File Offset: 0x0003FFEE
	public override int SortOrder()
	{
		return 3;
	}

	// Token: 0x06000D19 RID: 3353 RVA: 0x00041DF1 File Offset: 0x0003FFF1
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Region);
	}

	// Token: 0x06000D1A RID: 3354 RVA: 0x00041DFD File Offset: 0x0003FFFD
	public override bool CancelUponCombat()
	{
		return true;
	}

	// Token: 0x06000D1B RID: 3355 RVA: 0x00041E00 File Offset: 0x00040000
	public override bool MustAcceptCombat()
	{
		return true;
	}

	// Token: 0x06000D1C RID: 3356 RVA: 0x00041E03 File Offset: 0x00040003
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.ShipsWithSpecialModuleRule(this.RequiredCapability()).Count > 0;
	}

	// Token: 0x06000D1D RID: 3357 RVA: 0x00041E20 File Offset: 0x00040020
	public bool CanLandArmy(TIGameState actorState)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (!ref_fleet.transferAssigned && !ref_fleet.inCombatOrWaitingForCombat && ref_fleet.orbitState.interfaceOrbit && ref_fleet.orbitState.barycenter.isEarth)
		{
			return ref_fleet.ships.Where<TISpaceShipState>((TISpaceShipState ship) => ship.landArmyEligible).Any<TISpaceShipState>();
		}
		return false;
	}

	// Token: 0x06000D1E RID: 3358 RVA: 0x00041E94 File Offset: 0x00040094
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return this.CanLandArmy(actorState) && base.ActorCanPerformOperation_PassInterruptCheck(actorState);
	}

	// Token: 0x06000D1F RID: 3359 RVA: 0x00041EA8 File Offset: 0x000400A8
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 3f;
	}

	// Token: 0x06000D20 RID: 3360 RVA: 0x00041EB0 File Offset: 0x000400B0
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		List<TIGameState> list = new List<TIGameState>();
		foreach (TIRegionState tiregionState in GameStateManager.AllRegions())
		{
			if (!tiregionState.alienLanding.landingPresent && (tiregionState.nation.alienNation || !tiregionState.antiSpaceDefenses || (tiregionState.nation.executiveFaction != null && tiregionState.nation.allies.Contains(GameStateManager.AlienNation()) && tiregionState.nation.executiveFaction.IsAlienProxy)))
			{
				list.Add(tiregionState);
			}
		}
		return list;
	}

	// Token: 0x06000D21 RID: 3361 RVA: 0x00041F44 File Offset: 0x00040144
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		if (this.CanLandArmy(actorState))
		{
			TISpaceFleetState ref_fleet = actorState.ref_fleet;
			TIRegionState ref_region = target.ref_region;
			foreach (TISpaceShipState tispaceShipState in ref_fleet.ships)
			{
				if (tispaceShipState.landArmyEligible)
				{
					ref_region.alienLanding.TriggerLanding(-1f);
					foreach (TICouncilorState ticouncilorState in tispaceShipState.councilorPassengers)
					{
						ticouncilorState.SetLocation(ref_region);
					}
					tispaceShipState.DestroyShip(false, null);
					TIEffectsState.AddEffect(TemplateManager.Find<TIEffectTemplate>("Effect_ManyAliensOnEarth", false), GameStateManager.AlienFaction(), null, null, "");
					break;
				}
			}
		}
	}
}
