using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000324 RID: 804
public class LandOnSurfaceOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000D58 RID: 3416 RVA: 0x000429B4 File Offset: 0x00040BB4
	public override int SortOrder()
	{
		return 12;
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x000429B8 File Offset: 0x00040BB8
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000D5A RID: 3418 RVA: 0x000429BB File Offset: 0x00040BBB
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000D5B RID: 3419 RVA: 0x000429BE File Offset: 0x00040BBE
	public override bool CancelUponCombat()
	{
		return true;
	}

	// Token: 0x06000D5C RID: 3420 RVA: 0x000429C4 File Offset: 0x00040BC4
	private bool CanLandOnSurface(TIGameState actorState)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		return !ref_fleet.transferAssigned && !ref_fleet.landed && !ref_fleet.inCombatOrWaitingForCombat && ref_fleet.orbitState.interfaceOrbit && !ref_fleet.orbitState.barycenter.isEarth && (double)ref_fleet.fullyLoadedAcceleration_gs >= actorState.ref_fleet.orbitState.barycenter.ref_spaceBody.surfaceGravity_g;
	}

	// Token: 0x06000D5D RID: 3421 RVA: 0x00042A37 File Offset: 0x00040C37
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return actorState.isSpaceFleetState && this.CanLandOnSurface(actorState) && base.ActorCanPerformOperation_PassInterruptCheck(actorState) && this.GetPossibleTargets(actorState, null).Count > 0;
	}

	// Token: 0x06000D5E RID: 3422 RVA: 0x00042A65 File Offset: 0x00040C65
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet == actorState && !actorState.ref_fleet.transferAssigned && !actorState.ref_fleet.landed;
	}

	// Token: 0x06000D5F RID: 3423 RVA: 0x00042A92 File Offset: 0x00040C92
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0.041666668f + (float)actorState.ref_fleet.orbitalPeriod_s * 0.5f / 86400f;
	}

	// Token: 0x06000D60 RID: 3424 RVA: 0x00042AB4 File Offset: 0x00040CB4
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		TISpaceBodyState ref_spaceBody = actorState.ref_orbit.barycenter.ref_spaceBody;
		TIOrbitState tiorbitState = ref_spaceBody.interfaceOrbits.MinBy<TIOrbitState, double>((TIOrbitState x) => x.averageOrbitalVelocity_kps);
		List<TIGameState> list = new List<TIGameState>();
		TIHabSiteState[] habSites = ref_spaceBody.habSites;
		int i = 0;
		Func<TISpaceFleetState, bool> <>9__2;
		while (i < habSites.Length)
		{
			TIHabSiteState site = habSites[i];
			if (!(site.ref_hab != null) || !(site.ref_hab.faction != actorState.ref_faction))
			{
				goto IL_0101;
			}
			if (site.ref_hab.SpaceCombatValue() <= 0f)
			{
				IEnumerable<TISpaceFleetState> dockedFleets = site.ref_hab.dockedFleets;
				Func<TISpaceFleetState, bool> func;
				if ((func = <>9__2) == null)
				{
					func = (<>9__2 = (TISpaceFleetState x) => x.faction.permanentAlly(actorState.ref_faction));
				}
				if (dockedFleets.All<TISpaceFleetState>(func))
				{
					goto IL_0101;
				}
			}
			IL_0252:
			i++;
			continue;
			IL_0101:
			double DVToLand = site.DeltaVToLandFromInterface_kps(actorState.ref_fleet.orbitState, (double)actorState.ref_fleet.maxAcceleration_mps2, false, actorState.ref_fleet.ships.All<TISpaceShipState>((TISpaceShipState x) => x.SpecialModuleRules(false).Contains(SpecialModuleRule.ImmunetoAerobrakingDamage)));
			double DVToLaunch = tiorbitState.DeltaVToReachFromSurface_kps(site.latitude, (double)actorState.ref_fleet.maxAcceleration_mps2);
			bool flag = site.ref_hab != null && site.ref_hab.AllowsResupply(actorState.ref_faction, true, false);
			bool flag2 = actorState.ref_fleet.ships.All<TISpaceShipState>((TISpaceShipState x) => (double)x.currentDeltaV_kps >= DVToLand);
			bool flag3 = flag || actorState.ref_fleet.ships.All<TISpaceShipState>((TISpaceShipState x) => (double)x.currentDeltaV_kps >= DVToLand + DVToLaunch || x.CanRefuelFromHabSite(site));
			if (!flag2 || !flag3)
			{
				goto IL_0252;
			}
			if (site.ref_hab != null)
			{
				list.Add(site.ref_habSite);
				goto IL_0252;
			}
			list.Add(site);
			goto IL_0252;
		}
		return list.OrderByDescending<TIGameState, bool>((TIGameState x) => x.ref_hab != null).ToList<TIGameState>();
	}

	// Token: 0x06000D61 RID: 3425 RVA: 0x00042D4D File Offset: 0x00040F4D
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_BaseHabSite);
	}

	// Token: 0x06000D62 RID: 3426 RVA: 0x00042D5C File Offset: 0x00040F5C
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		if (this.CanLandOnSurface(actorState))
		{
			if (actorState.ref_fleet.dockedAtHab)
			{
				actorState.ref_fleet.DepartFromDockingLocation();
			}
			TIHabState ref_hab = target.ref_hab;
			if (ref_hab != null && ref_hab.IsBase)
			{
				actorState.ref_fleet.Dock(target.ref_hab, false);
			}
			else
			{
				actorState.ref_fleet.Land(target.ref_habSite);
			}
			TINotificationQueueState.LogFleetLanded(actorState.ref_fleet);
		}
	}
}
