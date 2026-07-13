using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200025A RID: 602
public class TIMissionResolution_Contested : TIMissionResolution
{
	// Token: 0x17000100 RID: 256
	// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00024892 File Offset: 0x00022A92
	public override bool automaticSuccess
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x00024898 File Offset: 0x00022A98
	public override TIMissionResult GetMissionOutcome(TIMissionTemplate mission, TICouncilorState councilor = null, TIGameState target = null, float resourcesSpent = 0f)
	{
		float successChance = this.GetSuccessChance(mission, councilor, target, resourcesSpent, false);
		float num = TIUtilities.RandomFloatValue();
		if (councilor.turned && ((successChance <= councilor.autofailMissionsValue && num <= successChance) || councilor.AutofailTurnedCouncilor(mission, target)))
		{
			float num2 = successChance + 0.01f;
			float num3 = successChance + 0.9f * (1f - successChance);
			num = TIUtilities.RandomRange(num2, num3);
		}
		num = (float)Math.Truncate((double)(num * 1000f)) / 1000f;
		TIMissionResult timissionResult = new TIMissionResult
		{
			roll = num
		};
		if (num <= successChance / 10f)
		{
			timissionResult.outcome = TIMissionOutcome.CriticalSuccess;
		}
		else if (num <= successChance)
		{
			timissionResult.outcome = TIMissionOutcome.Success;
		}
		else
		{
			float num4 = 1f - (1f - successChance) / 10f;
			if (num >= num4)
			{
				timissionResult.outcome = TIMissionOutcome.CriticalFailure;
			}
			else
			{
				timissionResult.outcome = TIMissionOutcome.Failure;
			}
		}
		return timissionResult;
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x0002496C File Offset: 0x00022B6C
	public override float GetSuccessChance(TIMissionTemplate mission, TICouncilorState councilor = null, TIGameState target = null, float resourcesSpent = 0f, bool reValidateTarget = false)
	{
		if ((reValidateTarget && !mission.target.ValidTarget(mission.target.ValidateSingleTarget(mission, councilor, target))) || !councilor.active)
		{
			return 0f;
		}
		float num = this.Difficulty(mission, councilor, target, resourcesSpent);
		float num2 = 0.5f * Mathf.Pow(0.775f, Mathf.Abs(num));
		if (num >= 0f)
		{
			num2 = 1f - num2;
		}
		return num2;
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x000249DA File Offset: 0x00022BDA
	public List<TIMissionModifier> GetAttackingNonZeroModifiers(TIMissionTemplate mission, TICouncilorState councilor = null, TIGameState target = null, float resourcesSpent = 0f)
	{
		return this.GetNonZeroModifiers(mission, true, councilor, target, resourcesSpent);
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x000249E8 File Offset: 0x00022BE8
	public List<TIMissionModifier> GetDefendingNonZeroModifiers(TIMissionTemplate mission, TICouncilorState councilor = null, TIGameState target = null, float resourcesSpent = 0f)
	{
		return this.GetNonZeroModifiers(mission, false, councilor, target, resourcesSpent);
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x000249F8 File Offset: 0x00022BF8
	public List<TIMissionModifier> GetAllModifiers(TIMissionTemplate mission, bool attacking, TICouncilorState councilor, TIGameState target, float resourcesSpent)
	{
		List<TIMissionModifier> list = new List<TIMissionModifier>();
		if (attacking)
		{
			list.AddRange(this.attackingModifiers);
			CouncilorAttribute primaryAttackerStat = mission.primaryAttackerStat;
			foreach (TITraitTemplate titraitTemplate in councilor.traits)
			{
				TIMissionModifier_TraitModifier timissionModifier_TraitModifier = new TIMissionModifier_TraitModifier
				{
					trait = titraitTemplate,
					attacking = true,
					attribute = primaryAttackerStat
				};
				if (!list.Contains(timissionModifier_TraitModifier))
				{
					list.Add(timissionModifier_TraitModifier);
				}
			}
			foreach (Context context in mission.attackerContexts)
			{
				if (context != Context.None)
				{
					TIMissionModifier_ContextBased_Attacker timissionModifier_ContextBased_Attacker = new TIMissionModifier_ContextBased_Attacker
					{
						context = context,
						sourceFaction = councilor.faction
					};
					list.Add(timissionModifier_ContextBased_Attacker);
				}
			}
			list.Add(new TIMissionModifier_CampaignDifficulty_Attacker());
		}
		else
		{
			list.AddRange(this.defendingModifiers);
			CouncilorAttribute councilorAttribute = mission.primaryDefenderStat();
			if (target.ref_councilor != null)
			{
				foreach (TITraitTemplate titraitTemplate2 in target.ref_councilor.traits)
				{
					TIMissionModifier_TraitModifier timissionModifier_TraitModifier2 = new TIMissionModifier_TraitModifier
					{
						trait = titraitTemplate2,
						attacking = false,
						attribute = councilorAttribute
					};
					if (!list.Contains(timissionModifier_TraitModifier2))
					{
						list.Add(timissionModifier_TraitModifier2);
					}
				}
			}
			foreach (Context context2 in mission.defenderContexts)
			{
				if (context2 != Context.None)
				{
					list.Add(new TIMissionModifier_ContextBased_Defender
					{
						context = context2,
						sourceFaction = target.ref_faction
					});
				}
			}
			list.Add(new TIMissionModifier_CampaignDifficulty_Defender());
		}
		return list;
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x00024C10 File Offset: 0x00022E10
	protected List<TIMissionModifier> GetNonZeroModifiers(TIMissionTemplate mission, bool attacking, TICouncilorState councilor, TIGameState target, float resourcesSpent)
	{
		return (from x in this.GetAllModifiers(mission, attacking, councilor, target, resourcesSpent)
			where x.GetModifier(councilor, target, resourcesSpent, FactionResource.None) != 0f
			select x).ToList<TIMissionModifier>();
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x00024C6A File Offset: 0x00022E6A
	public float SumAttackingModifiers(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target, float resourcesSpent)
	{
		return this.SumModifiers(mission, this.GetAllModifiers(mission, true, councilor, target, resourcesSpent), councilor, target, resourcesSpent);
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x00024C83 File Offset: 0x00022E83
	public float SumDefendingModifiers(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target, float resourcesSpent)
	{
		return this.SumModifiers(mission, this.GetAllModifiers(mission, false, councilor, target, resourcesSpent), councilor, target, resourcesSpent);
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x00024C9C File Offset: 0x00022E9C
	private float SumModifiers(TIMissionTemplate mission, List<TIMissionModifier> modifiers, TICouncilorState councilor, TIGameState target, float resourcesSpent)
	{
		float num = 0f;
		foreach (TIMissionModifier timissionModifier in modifiers)
		{
			float num2 = num;
			TIMissionModifier timissionModifier2 = timissionModifier;
			TIMissionCost cost = mission.cost;
			num = num2 + timissionModifier2.GetModifier(councilor, target, resourcesSpent, (cost != null) ? cost.resourceType : FactionResource.None);
		}
		return num;
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x00024D0C File Offset: 0x00022F0C
	public float Difficulty(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target, float resourcesSpent)
	{
		return this.SumAttackingModifiers(mission, councilor, target, resourcesSpent) - this.SumDefendingModifiers(mission, councilor, target, resourcesSpent);
	}

	// Token: 0x04000610 RID: 1552
	public const float scaling = 0.775f;

	// Token: 0x04000611 RID: 1553
	public const float failureChanceAtBalance = 0.5f;

	// Token: 0x04000612 RID: 1554
	public const float criticalCutPoint = 10f;
}
