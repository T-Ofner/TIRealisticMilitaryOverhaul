using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000300 RID: 768
public class RazeRegionOperation : TIArmyOperationTemplate
{
	// Token: 0x06000C3C RID: 3132 RVA: 0x0003FEF3 File Offset: 0x0003E0F3
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return base.ActorCanPerformOperation(actorState, target) && !actorState.ref_army.InBattleWithArmies() && !actorState.ref_army.atSea;
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x0003FF1C File Offset: 0x0003E11C
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000C3E RID: 3134 RVA: 0x0003FF1F File Offset: 0x0003E11F
	public override int SortOrder()
	{
		return 4;
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x0003FF22 File Offset: 0x0003E122
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Region);
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x0003FF2E File Offset: 0x0003E12E
	public override string GetSuccessHeadline(TIArmyState army, TIGameState target)
	{
		return Loc.T("RazeRegionOperation.success.hed", new object[] { army.displayName, target.displayName });
	}

	// Token: 0x06000C41 RID: 3137 RVA: 0x0003FF52 File Offset: 0x0003E152
	public override string GetSuccessSummary(TIArmyState army, TIGameState target)
	{
		return Loc.T("RazeRegionOperation.success.summary", new object[] { army.displayName, target.displayName });
	}

	// Token: 0x06000C42 RID: 3138 RVA: 0x0003FF76 File Offset: 0x0003E176
	public override string GetSuccessDetail(TIArmyState army, TIGameState target)
	{
		return Loc.T("RazeRegionOperation.success.detail", new object[] { army.displayName, target.displayName });
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x0003FF9C File Offset: 0x0003E19C
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		List<TIGameState> list = new List<TIGameState>();
		if (actorState.isArmyState)
		{
			TIArmyState ref_army = actorState.ref_army;
			if (ref_army.CanTakeOffensiveAction && (ref_army.currentRegion.PartofOccupyingAlliance(ref_army.homeNation) || (ref_army.homeNation.civilWar && ref_army.currentNation == ref_army.homeNation)))
			{
				list.Add(ref_army.currentRegion);
			}
		}
		return list;
	}

	// Token: 0x06000C44 RID: 3140 RVA: 0x00040006 File Offset: 0x0003E206
	public override bool WarnTarget(TIGameState target)
	{
		return true;
	}

	// Token: 0x06000C45 RID: 3141 RVA: 0x00040009 File Offset: 0x0003E209
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 28f;
	}

	// Token: 0x06000C46 RID: 3142 RVA: 0x00040010 File Offset: 0x0003E210
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		TIArmyState ref_army = actorState.ref_army;
		TIRegionState ref_region = target.ref_region;
		if (!ref_region.nation.alienNation)
		{
			TIFactionState faction = ref_army.faction;
			if (faction != null)
			{
				faction.CommitAtrocity(5, TIFactionState.AtrocityCause.ArmyRazeHumanNationRegions, false, 0.333f);
			}
		}
		ref_region.ApplyDamageToRegion(ref_army.techLevel / 10f * ref_army.strength, ref_army.faction, ref_army.homeNation, true, false, true, false);
		TINotificationQueueState.LogArmyCompletesOperation(ref_army, this, target, TIMissionOutcome.Success, "");
	}

	// Token: 0x06000C47 RID: 3143 RVA: 0x00040086 File Offset: 0x0003E286
	public override bool Repeatable()
	{
		return true;
	}
}
