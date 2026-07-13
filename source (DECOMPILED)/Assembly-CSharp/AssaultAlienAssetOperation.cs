using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020002FE RID: 766
public class AssaultAlienAssetOperation : TIArmyOperationTemplate, IContestedOperation
{
	// Token: 0x06000C1E RID: 3102 RVA: 0x0003F821 File Offset: 0x0003DA21
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000C1F RID: 3103 RVA: 0x0003F824 File Offset: 0x0003DA24
	public override int SortOrder()
	{
		return 2;
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x0003F827 File Offset: 0x0003DA27
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_AlienAsset);
	}

	// Token: 0x06000C21 RID: 3105 RVA: 0x0003F833 File Offset: 0x0003DA33
	public string targetStr(TIGameState target)
	{
		if (target.isRegionXenoformingState)
		{
			return "xenoforming";
		}
		if (target.isRegionAlienFacility)
		{
			return "facility";
		}
		if (target.isRegionLandedUFO)
		{
			return "landedUFO";
		}
		return string.Empty;
	}

	// Token: 0x06000C22 RID: 3106 RVA: 0x0003F864 File Offset: 0x0003DA64
	public override string GetSuccessHeadline(TIArmyState army, TIGameState target)
	{
		return Loc.T(new StringBuilder("AssaultAlienAssetOperation.").Append(this.targetStr(target)).Append(".success.hed").ToString(), new object[] { army.displayName });
	}

	// Token: 0x06000C23 RID: 3107 RVA: 0x0003F89F File Offset: 0x0003DA9F
	public override string GetFailureHeadline(TIArmyState army, TIGameState target)
	{
		return Loc.T(new StringBuilder("AssaultAlienAssetOperation.").Append(this.targetStr(target)).Append(".failure.hed").ToString(), new object[] { army.displayName });
	}

	// Token: 0x06000C24 RID: 3108 RVA: 0x0003F8DC File Offset: 0x0003DADC
	public override string GetSuccessSummary(TIArmyState army, TIGameState target)
	{
		return Loc.T(new StringBuilder("AssaultAlienAssetOperation.").Append(this.targetStr(target)).Append(".success.summary").ToString(), new object[]
		{
			army.displayNameWithArticleCapitalized,
			target.ref_region.displayName
		});
	}

	// Token: 0x06000C25 RID: 3109 RVA: 0x0003F930 File Offset: 0x0003DB30
	public override string GetFailureSummary(TIArmyState army, TIGameState target)
	{
		return Loc.T(new StringBuilder("AssaultAlienAssetOperation.").Append(this.targetStr(target)).Append(".failure.summary").ToString(), new object[]
		{
			army.displayNameWithArticleCapitalized,
			target.ref_region.displayName
		});
	}

	// Token: 0x06000C26 RID: 3110 RVA: 0x0003F984 File Offset: 0x0003DB84
	public override string GetSuccessDetail(TIArmyState army, TIGameState target)
	{
		return Loc.T(new StringBuilder("AssaultAlienAssetOperation.").Append(this.targetStr(target)).Append(".success.detail").ToString(), new object[]
		{
			army.displayNameWithArticleCapitalized,
			target.ref_region.displayName
		});
	}

	// Token: 0x06000C27 RID: 3111 RVA: 0x0003F9D8 File Offset: 0x0003DBD8
	public override string GetFailureDetail(TIArmyState army, TIGameState target)
	{
		return Loc.T(new StringBuilder("AssaultAlienAssetOperation.").Append(this.targetStr(target)).Append(".failure.detail").ToString(), new object[]
		{
			army.displayNameWithArticleCapitalized,
			target.ref_region.displayName
		});
	}

	// Token: 0x06000C28 RID: 3112 RVA: 0x0003FA2C File Offset: 0x0003DC2C
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		TIFactionState ref_faction = actorState.ref_faction;
		return (!(ref_faction != null) || (!ref_faction.IsAlienFaction && !ref_faction.IsAlienProxy)) && base.OpVisibleToActor(actorState, targetState);
	}

	// Token: 0x06000C29 RID: 3113 RVA: 0x0003FA63 File Offset: 0x0003DC63
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return base.ActorCanPerformOperation(actorState, target) && !actorState.ref_army.InBattleWithArmies() && !actorState.ref_army.atSea;
	}

	// Token: 0x06000C2A RID: 3114 RVA: 0x0003FA8C File Offset: 0x0003DC8C
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		List<TIGameState> list = new List<TIGameState>();
		TIArmyState ref_army = actorState.ref_army;
		if (ref_army != null && ref_army.CanTakeOffensiveAction)
		{
			foreach (TIRegionAlienAssetState tiregionAlienAssetState in ref_army.currentRegion.alienAssets)
			{
				if (tiregionAlienAssetState.Extant() && ref_army.faction != null && tiregionAlienAssetState.VisibleToFaction(ref_army.faction) && !tiregionAlienAssetState.UnderArmyAssault() && ((!tiregionAlienAssetState.isRegionLandedUFO && !tiregionAlienAssetState.isRegionAlienFacility) || !GameStateManager.AlienNation().extant || !actorState.ref_army.homeNation.allies.Contains(GameStateManager.AlienNation())))
				{
					list.Add(tiregionAlienAssetState);
				}
			}
		}
		return list;
	}

	// Token: 0x06000C2B RID: 3115 RVA: 0x0003FB4E File Offset: 0x0003DD4E
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 7f;
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x0003FB58 File Offset: 0x0003DD58
	public float GetSuccessChance(TIGameState actor, TIGameState defender)
	{
		float num = actor.ref_army.adjustedTechLevel * actor.ref_army.strength;
		float armyAssaultDefenseScore = defender.ref_regionAlienAsset.GetArmyAssaultDefenseScore();
		float num2 = num - armyAssaultDefenseScore;
		float num3 = 0.5f * Mathf.Pow(0.775f, Mathf.Abs(num2));
		if (num2 >= 0f)
		{
			num3 = 1f - num3;
		}
		return num3;
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x0003FBB4 File Offset: 0x0003DDB4
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		if (!actor.ref_army.homeNation.IsAtWarWith(GameStateManager.AlienNation()) && (target.isRegionLandedUFO || (target.isRegionAlienFacility && GameStateManager.AlienNation().extant)) && !actor.ref_army.AlienMegafaunaArmy)
		{
			GameStateManager.AlienNation().DeclareFullWar(GameStateManager.AlienFaction(), actor.ref_army.homeNation);
			TINotificationQueueState.LogPolicyAdopted(PolicyManager.policies[PolicyType.WarOption] as TIPolicyOption, GameStateManager.AlienNation(), actor.ref_army.homeNation, null, 1, "", "");
		}
		return base.OperationConfirmed(actor, target, opCompleteDate);
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x0003FC58 File Offset: 0x0003DE58
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		if (target.ref_regionAlienEntity.Extant())
		{
			TIArmyState ref_army = actorState.ref_army;
			float successChance = this.GetSuccessChance(actorState, target);
			float num = TIUtilities.RandomFloatValue();
			TIMissionOutcome timissionOutcome;
			if (num <= successChance / 10f)
			{
				timissionOutcome = TIMissionOutcome.CriticalSuccess;
			}
			else if (num <= successChance)
			{
				timissionOutcome = TIMissionOutcome.Success;
			}
			else
			{
				float num2 = 1f - (1f - successChance) / 10f;
				if (num >= num2)
				{
					timissionOutcome = TIMissionOutcome.CriticalFailure;
				}
				else
				{
					timissionOutcome = TIMissionOutcome.Failure;
				}
			}
			if (target.isRegionXenoformingState)
			{
				timissionOutcome = ref_army.AssaultAlienAsset(target.ref_xenoforming, timissionOutcome);
			}
			else if (target.isRegionLandedUFO)
			{
				timissionOutcome = ref_army.AssaultAlienAsset(target.ref_UFOLanding, timissionOutcome);
			}
			else if (target.isRegionAlienFacility)
			{
				timissionOutcome = ref_army.AssaultAlienAsset(target.ref_alienFacility, timissionOutcome);
			}
			if (!ref_army.deleted)
			{
				TINotificationQueueState.LogArmyCompletesOperation(ref_army, this, target, timissionOutcome, "");
			}
		}
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x0003FD1D File Offset: 0x0003DF1D
	public override bool Repeatable()
	{
		return true;
	}
}
