using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020002FB RID: 763
public class AnnexRegionOperation : TIArmyOperationTemplate
{
	// Token: 0x06000BFA RID: 3066 RVA: 0x0003F4DC File Offset: 0x0003D6DC
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000BFB RID: 3067 RVA: 0x0003F4DF File Offset: 0x0003D6DF
	public override int SortOrder()
	{
		return 1;
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x0003F4E2 File Offset: 0x0003D6E2
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Region);
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x0003F4EE File Offset: 0x0003D6EE
	public override bool IsCombatOperation()
	{
		return true;
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x0003F4F4 File Offset: 0x0003D6F4
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		TIArmyState ref_army = actorState.ref_army;
		TIRegionState ref_region = target.ref_region;
		return Mathf.Clamp(90f * ref_region.RegionArmyActionMultiplier(false) * ((ref_region.terrain == TerrainType.Rugged) ? 1.25f : 1f), 45f, 270f) * (ref_region.nation.militaryTechLevel / ref_army.techLevel);
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x0003F554 File Offset: 0x0003D754
	public override string GetDescription(TIGameState actorState = null, TIGameState target = null)
	{
		StringBuilder stringBuilder = new StringBuilder(Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[] { TIGlobalConfig.globalConfig.armyStrengthToLiberate.ToPercent("P0") }));
		if (actorState != null)
		{
			TIArmyState ref_army = actorState.ref_army;
			if (this.ArmyCanAnnex(ref_army) && !ref_army.homeNation.claims.Contains(ref_army.currentRegion))
			{
				TINationState tinationState = TIRegionState.LiberationTarget(ref_army);
				if (tinationState != null)
				{
					stringBuilder.Append(Loc.T("AnnexRegionOperation.bonus", new object[] { tinationState.displayNameWithArticle }));
				}
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000C00 RID: 3072 RVA: 0x0003F60F File Offset: 0x0003D80F
	private bool ArmyCanAnnex(TIArmyState army)
	{
		return army.armyType == ArmyType.Human && !army.InBattleWithArmies() && army.strength >= TIGlobalConfig.globalConfig.armyStrengthToLiberate && army.currentRegion.ValidRegionToAnnexOrLiberate(army);
	}

	// Token: 0x06000C01 RID: 3073 RVA: 0x0003F641 File Offset: 0x0003D841
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_army.armyType == ArmyType.Human;
	}

	// Token: 0x06000C02 RID: 3074 RVA: 0x0003F651 File Offset: 0x0003D851
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return this.ArmyCanAnnex(actorState.ref_army);
	}

	// Token: 0x06000C03 RID: 3075 RVA: 0x0003F660 File Offset: 0x0003D860
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		if (actorState.isArmyState)
		{
			TIArmyState ref_army = actorState.ref_army;
			if (this.ArmyCanAnnex(ref_army))
			{
				return new List<TIGameState> { ref_army.currentRegion };
			}
		}
		return new List<TIGameState>();
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x0003F69C File Offset: 0x0003D89C
	public override bool HasResourceCost()
	{
		return true;
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x0003F6A0 File Offset: 0x0003D8A0
	public override List<TIResourcesCost> ResourceCostOptions(TIFactionState faction, TIGameState target, TIGameState actor, bool checkCanAfford = true)
	{
		TIResourcesCost tiresourcesCost = new TIResourcesCost(FactionResource.Influence, 100f);
		tiresourcesCost.SetCompletionTime_Days(this.GetDuration_days(actor, target, null));
		return new List<TIResourcesCost> { tiresourcesCost };
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x0003F6D4 File Offset: 0x0003D8D4
	public override void OnOperationCancel(TIGameState actorState, TIGameState target, TIDateTime opCompleteDate)
	{
		target.ref_region.EndAnnexation();
	}

	// Token: 0x06000C07 RID: 3079 RVA: 0x0003F6E4 File Offset: 0x0003D8E4
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		if (base.OperationConfirmed(actor, target, opCompleteDate))
		{
			TIArmyState ref_army = actor.ref_army;
			ref_army.currentRegion.BeginAnnexation(ref_army, this.GetDuration_days(actor, target, null));
			return true;
		}
		return false;
	}

	// Token: 0x06000C08 RID: 3080 RVA: 0x0003F71B File Offset: 0x0003D91B
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
	}

	// Token: 0x04000E60 RID: 3680
	public const float baselineAnnexationDuration_days = 90f;

	// Token: 0x04000E61 RID: 3681
	public const int influenceCost = 100;
}
