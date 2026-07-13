using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000325 RID: 805
public abstract class BombardOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000D64 RID: 3428
	public abstract float bombardmentAltitude_km(TISpaceBodyState targetBody);

	// Token: 0x06000D65 RID: 3429 RVA: 0x00042DD6 File Offset: 0x00040FD6
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.EffectWithDuration;
	}

	// Token: 0x06000D66 RID: 3430 RVA: 0x00042DD9 File Offset: 0x00040FD9
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000D67 RID: 3431 RVA: 0x00042DDC File Offset: 0x00040FDC
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return !actorState.ref_fleet.transferAssigned && actorState.ref_fleet.orbitState.barycenter.isSpaceBodyState && actorState.ref_fleet.BombardmentValue(actorState.ref_fleet.ref_spaceBody) > 0f;
	}

	// Token: 0x06000D68 RID: 3432 RVA: 0x00042E2C File Offset: 0x0004102C
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 14f;
	}

	// Token: 0x06000D69 RID: 3433 RVA: 0x00042E33 File Offset: 0x00041033
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Bombardment);
	}

	// Token: 0x06000D6A RID: 3434 RVA: 0x00042E3F File Offset: 0x0004103F
	public override bool ExecuteUponCancel()
	{
		return true;
	}

	// Token: 0x06000D6B RID: 3435 RVA: 0x00042E42 File Offset: 0x00041042
	public override bool Repeatable()
	{
		return true;
	}

	// Token: 0x06000D6C RID: 3436 RVA: 0x00042E45 File Offset: 0x00041045
	public override bool CanCancel()
	{
		return true;
	}

	// Token: 0x06000D6D RID: 3437 RVA: 0x00042E48 File Offset: 0x00041048
	public override bool CancelUponCombat()
	{
		return true;
	}

	// Token: 0x06000D6E RID: 3438 RVA: 0x00042E4B File Offset: 0x0004104B
	public override bool MustAcceptCombat()
	{
		return true;
	}

	// Token: 0x06000D6F RID: 3439 RVA: 0x00042E4E File Offset: 0x0004104E
	public override bool WarnTarget(TIGameState target)
	{
		return target.isHabState && target.ref_hab.AtrocitiesFromDestruction() > 0;
	}

	// Token: 0x06000D70 RID: 3440 RVA: 0x00042E68 File Offset: 0x00041068
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		return !ref_fleet.transferAssigned && !ref_fleet.dockedOrLanded && ref_fleet.orbitState.barycenter.isSpaceBodyState && ref_fleet.orbitState.interfaceOrbit && !ref_fleet.orbitState.template.synch && !ref_fleet.inCombatOrWaitingForCombat && actorState.ref_fleet.BombardmentValue(actorState.ref_fleet.ref_spaceBody) > 0f && base.ActorCanPerformOperation_PassInterruptCheck(actorState) && this.GetPossibleTargets(actorState, null).Count > 0 && (target == null || !target.archived);
	}

	// Token: 0x06000D71 RID: 3441 RVA: 0x00042F18 File Offset: 0x00041118
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		TISpaceFleetState fleet = actorState.ref_fleet;
		TIOrbitState orbitState = fleet.orbitState;
		TISpaceBodyState ref_spaceBody = orbitState.ref_spaceBody;
		TIFactionState bombingFaction = actorState.ref_faction;
		List<TIGameState> list = new List<TIGameState>();
		if (orbitState.ref_spaceBody.isEarth)
		{
			bool flag = !bombingFaction.permanentAlly(GameStateManager.AlienFaction()) && (float)GameStateManager.AlienNation().regions.Count >= (float)GameStateManager.AllRegions().Length * 0.9f;
			List<TIRegionState> list2 = new List<TIRegionState>();
			List<TIRegionState> list3 = new List<TIRegionState>();
			if (flag || bombingFaction.IsAlienFaction)
			{
				list3 = GameStateManager.AllRegions().ToList<TIRegionState>();
			}
			else
			{
				Func<TINationState, bool> <>9__0;
				Func<TINationState, bool> <>9__1;
				foreach (TINationState tinationState in GameStateManager.AllExtantNations())
				{
					if (tinationState.FactionHasControlPoint(fleet.faction))
					{
						goto IL_0107;
					}
					IEnumerable<TINationState> allies = tinationState.allies;
					Func<TINationState, bool> func;
					if ((func = <>9__0) == null)
					{
						func = (<>9__0 = (TINationState x) => x.FactionHasControlPoint(fleet.faction));
					}
					if (allies.Any<TINationState>(func))
					{
						goto IL_0107;
					}
					IL_0114:
					IEnumerable<TINationState> wars = tinationState.wars;
					Func<TINationState, bool> func2;
					if ((func2 = <>9__1) == null)
					{
						func2 = (<>9__1 = (TINationState x) => x.FactionHasControlPoint(fleet.faction));
					}
					if (wars.Any<TINationState>(func2))
					{
						list3.AddRangeUnique<TIRegionState>(tinationState.regions);
						continue;
					}
					continue;
					IL_0107:
					list2.AddRangeUnique<TIRegionState>(tinationState.regions);
					goto IL_0114;
				}
			}
			Func<TIArmyState, bool> <>9__2;
			foreach (TIRegionState tiregionState in list3)
			{
				List<TIGameState> list4 = list;
				IEnumerable<TIArmyState> armies = tiregionState.armies;
				Func<TIArmyState, bool> func3;
				if ((func3 = <>9__2) == null)
				{
					func3 = (<>9__2 = (TIArmyState x) => !bombingFaction.permanentAlly(x.faction));
				}
				list4.AddRange(armies.Where<TIArmyState>(func3));
				list.AddRange(tiregionState.spaceFacilities.Where<TIRegionSpaceFacilityState>((TIRegionSpaceFacilityState x) => x.Extant()));
				if (tiregionState.xenoforming.VisibleToFaction(bombingFaction))
				{
					list.Add(tiregionState.xenoforming);
				}
				list.Add(tiregionState);
			}
			using (List<TIRegionState>.Enumerator enumerator2 = list2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					TIRegionState region = enumerator2.Current;
					if (!bombingFaction.IsAlienFaction)
					{
						list.AddRange(region.armies.Where<TIArmyState>((TIArmyState x) => x.AlienMegafaunaArmy));
					}
					list.AddRange(region.armies.Where<TIArmyState>((TIArmyState x) => !x.AlienMegafaunaArmy && x.homeNation.wars.Contains(region.nation)));
					if (!bombingFaction.IsAlienFaction && region.xenoforming.VisibleToFaction(bombingFaction))
					{
						list.Add(region.xenoforming);
					}
				}
			}
			if (!bombingFaction.permanentAlly(GameStateManager.AlienFaction()))
			{
				list.AddRange(bombingFaction.KnownAlienFacilities);
				list.AddRange(bombingFaction.KnownUFOLandings);
			}
		}
		else
		{
			Func<TIFactionState, bool> <>9__7;
			Func<TISpaceFleetState, bool> <>9__6;
			foreach (TIHabSiteState tihabSiteState in ref_spaceBody.habSites)
			{
				if (tihabSiteState.hasPlannedOrOperatingBase)
				{
					IEnumerable<TIFactionState> ref_factions = tihabSiteState.hab.ref_factions;
					Func<TIFactionState, bool> func4;
					if ((func4 = <>9__7) == null)
					{
						func4 = (<>9__7 = (TIFactionState x) => x.permanentAlly(bombingFaction));
					}
					if (ref_factions.None<TIFactionState>(func4) && tihabSiteState.hab.PresentModules().Count > 0)
					{
						list.Add(tihabSiteState.hab);
					}
				}
				List<TIGameState> list5 = list;
				IEnumerable<TISpaceFleetState> landedFleets = tihabSiteState.landedFleets;
				Func<TISpaceFleetState, bool> func5;
				if ((func5 = <>9__6) == null)
				{
					func5 = (<>9__6 = (TISpaceFleetState x) => !x.faction.permanentAlly(bombingFaction));
				}
				list5.AddRange(landedFleets.Where<TISpaceFleetState>(func5));
			}
		}
		return list.Distinct<TIGameState>().ToList<TIGameState>();
	}

	// Token: 0x06000D72 RID: 3442 RVA: 0x00043358 File Offset: 0x00041558
	public override bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost = null, Trajectory trajectory = null)
	{
		if (base.OnOperationConfirm(actorState, target, null, null))
		{
			if (target.isRegionState && !target.ref_nation.alienNation)
			{
				actorState.ref_faction.CommitAtrocity(1, TIFactionState.AtrocityCause.SpaceBombardHumanNationRegions, false, 0.333f);
			}
			actorState.ref_fleet.InitiateBombardment(target, false, this.bombardmentAltitude_km(target.ref_spaceBody));
			actorState.ref_fleet.AddFleetLog("Bombarding " + target.GetType().ToString());
			return true;
		}
		return false;
	}

	// Token: 0x06000D73 RID: 3443 RVA: 0x000433D8 File Offset: 0x000415D8
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (ref_fleet.endBombardmentReason == TISpaceFleetState.EndBombardmentReason.None)
		{
			ref_fleet.endBombardmentReason = TISpaceFleetState.EndBombardmentReason.DurationExpired;
		}
		ref_fleet.EndBombardment(ref_fleet.endBombardmentReason);
		if (ref_fleet.huntingXenofauna)
		{
			if (!ref_fleet.CanHuntXenofauna())
			{
				ref_fleet.SetHuntingXenofauna(false, true);
				return;
			}
			ref_fleet.AttemptBombardXenofauna();
		}
	}

	// Token: 0x06000D74 RID: 3444 RVA: 0x00043428 File Offset: 0x00041628
	public override string GetDescription(TIGameState actorState = null, TIGameState target = null)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[] { this.bombardmentAltitude_km((target != null) ? target.ref_spaceBody : null).ToString("N0") });
	}

	// Token: 0x06000D75 RID: 3445 RVA: 0x00043481 File Offset: 0x00041681
	public override List<Type> BreakthroughOps()
	{
		return new List<Type>
		{
			typeof(CancelFleetOperation),
			typeof(MergeFleetOperation)
		};
	}

	// Token: 0x04000E65 RID: 3685
	public const float BOMBARDMENT_DURATION_DAYS = 14f;
}
