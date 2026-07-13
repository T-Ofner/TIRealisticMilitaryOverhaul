using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002FF RID: 767
public class AssaultSpaceFacilityOperation : TIArmyOperationTemplate
{
	// Token: 0x06000C31 RID: 3121 RVA: 0x0003FD28 File Offset: 0x0003DF28
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return base.ActorCanPerformOperation(actorState, target) && !actorState.ref_army.InBattleWithArmies() && !actorState.ref_army.atSea;
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x0003FD51 File Offset: 0x0003DF51
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x0003FD54 File Offset: 0x0003DF54
	public override int SortOrder()
	{
		return 3;
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x0003FD57 File Offset: 0x0003DF57
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_SpaceFacility);
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x0003FD63 File Offset: 0x0003DF63
	public override string GetSuccessHeadline(TIArmyState army, TIGameState target)
	{
		return Loc.T("AssaultSpaceFacilityOperation.success.hed", new object[] { army.displayName, target.displayName });
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x0003FD87 File Offset: 0x0003DF87
	public override string GetSuccessSummary(TIArmyState army, TIGameState target)
	{
		return Loc.T("AssaultSpaceFacilityOperation.success.summary", new object[]
		{
			army.displayName,
			target.displayName,
			target.ref_region.displayName
		});
	}

	// Token: 0x06000C37 RID: 3127 RVA: 0x0003FDB9 File Offset: 0x0003DFB9
	public override string GetSuccessDetail(TIArmyState army, TIGameState target)
	{
		return Loc.T("AssaultSpaceFacilityOperation.success.detail", new object[]
		{
			army.displayName,
			target.displayName,
			target.ref_region.displayName,
			target.ref_nation.displayName
		});
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x0003FDFC File Offset: 0x0003DFFC
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		List<TIGameState> list = new List<TIGameState>();
		if (actorState.isArmyState)
		{
			TIArmyState ref_army = actorState.ref_army;
			if (ref_army.CanTakeOffensiveAction && (ref_army.currentRegion.PartofOccupyingAlliance(ref_army.homeNation) || (ref_army.homeNation.civilWar && ref_army.currentNation == ref_army.homeNation)))
			{
				foreach (TIRegionSpaceFacilityState tiregionSpaceFacilityState in ref_army.currentRegion.spaceFacilities)
				{
					if (tiregionSpaceFacilityState.Extant() && !tiregionSpaceFacilityState.UnderArmyAssault())
					{
						list.Add(tiregionSpaceFacilityState);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x0003FEB8 File Offset: 0x0003E0B8
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 7f;
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x0003FEBF File Offset: 0x0003E0BF
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		target.ref_region.DestroySpaceFacility(target.ref_regionSpaceFacility.spaceFacilityType, true);
		TINotificationQueueState.LogArmyCompletesOperation(actorState.ref_army, this, target, TIMissionOutcome.Success, "");
	}
}
