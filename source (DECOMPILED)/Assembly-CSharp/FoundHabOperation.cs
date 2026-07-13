using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200033E RID: 830
public abstract class FoundHabOperation : TISpaceBodyOperationTemplate
{
	// Token: 0x06000E63 RID: 3683 RVA: 0x00048367 File Offset: 0x00046567
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000E64 RID: 3684
	public abstract int GetTier();

	// Token: 0x06000E65 RID: 3685
	public abstract Context GetRequiredConstructionTechEffectContext();

	// Token: 0x06000E66 RID: 3686
	public abstract string CoreModuleDataName(bool alien);

	// Token: 0x06000E67 RID: 3687 RVA: 0x0004836A File Offset: 0x0004656A
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return -1f;
	}

	// Token: 0x06000E68 RID: 3688 RVA: 0x00048371 File Offset: 0x00046571
	public TIHabModuleTemplate CoreModule(bool alien)
	{
		return TemplateManager.Find<TIHabModuleTemplate>(this.CoreModuleDataName(alien), false);
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x00048380 File Offset: 0x00046580
	public void FoundHab(TIFactionState faction, TIGameState location, int tier)
	{
		TIHabState tihabState = GameStateManager.CreateNewGameState<TIHabState>();
		tihabState.InitializeNewHab(faction, location, faction, tier, this.deliveryDuration_days, null);
		FactionGoal_FoundHab factionGoal_FoundHab = (from x in faction.AllFoundHabGoals(true)
			where x.location() == location
			select x).FirstOrDefault<TIFactionGoalState>() as FactionGoal_FoundHab;
		if (factionGoal_FoundHab != null)
		{
			factionGoal_FoundHab.SetHab(tihabState);
		}
		TINotificationQueueState.LogHabFounded(faction, tihabState, location);
	}

	// Token: 0x06000E6A RID: 3690 RVA: 0x000483F4 File Offset: 0x000465F4
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return actorState.ref_faction.AvailableMissionControl >= -this.CoreModule(actorState.ref_faction.IsAlienFaction).missionControl && target.ref_naturalSpaceObject.maxHabTier >= Mathf.Abs(this.GetTier()) && this.GetPossibleTargets(actorState, target).Any<TIGameState>((TIGameState x) => this.ResourceCostOptions(actorState.ref_faction, x, actorState, true).Count > 0);
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x00048480 File Offset: 0x00046680
	public override string GetDescription(TIGameState actorState = null, TIGameState target = null)
	{
		TIFactionState ref_faction = actorState.ref_faction;
		List<TIGameState> possibleTargets = this.GetPossibleTargets(actorState, target);
		StringBuilder stringBuilder = new StringBuilder(Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[]
		{
			-this.CoreModule(ref_faction.IsAlienFaction).missionControl,
			TemplateManager.global.missionControlInlineSpritePath
		}));
		List<TIResourcesCost> list = new List<TIResourcesCost>();
		new List<TIResourcesCost>();
		if (ref_faction.IsActiveHumanFaction || GameStateManager.AlienNation().extant)
		{
			TIHabModuleTemplate tihabModuleTemplate = this.CoreModule(ref_faction.IsAlienFaction);
			foreach (TIGameState tigameState in possibleTargets)
			{
				if (tihabModuleTemplate.CostFromEarth(ref_faction, tigameState, false).completionTime_days <= TemplateManager.global.maxHabBoostFromEarthDuration_days)
				{
					list.Add(tihabModuleTemplate.CostFromEarth(ref_faction, tigameState, false));
				}
			}
			list = list.OrderBy<TIResourcesCost, float>((TIResourcesCost x) => x.GetSingleCostValue(FactionResource.Boost)).ToList<TIResourcesCost>();
			if (list.Count > 0)
			{
				stringBuilder.Append(Loc.T("UI.Operations.MinimumCostEarth", new object[] { list[0].ToString("Relevant", false, false, actorState.ref_faction, false, FactionResource.None) }));
			}
			else
			{
				stringBuilder.Append(Loc.T("UI.Operations.CantReachFromEarth", new object[] { TemplateManager.global.maxHabBoostFromEarthDuration_days }));
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x00048628 File Offset: 0x00046828
	public override bool HasResourceCost()
	{
		return true;
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x0004862C File Offset: 0x0004682C
	public override List<TIResourcesCost> ResourceCostOptions(TIFactionState faction, TIGameState target, TIGameState actor, bool checkCanAfford = true)
	{
		List<TIResourcesCost> list = new List<TIResourcesCost>();
		TIHabModuleTemplate tihabModuleTemplate = this.CoreModule(faction.IsAlienFaction);
		if (faction.IsActiveHumanFaction || GameStateManager.AlienNation().extant)
		{
			TIResourcesCost tiresourcesCost = tihabModuleTemplate.CostFromEarth(faction, target, false);
			if ((!checkCanAfford || tiresourcesCost.CanAfford(faction, 1f, null, float.PositiveInfinity)) && tiresourcesCost.completionTime_days <= TemplateManager.global.maxHabBoostFromEarthDuration_days)
			{
				list.Add(tiresourcesCost);
			}
		}
		if (faction.MaxTierCanFoundAtLocation(target, false, false) >= Mathf.Abs(this.GetTier()))
		{
			TIResourcesCost tiresourcesCost2 = tihabModuleTemplate.CostFromSpace(faction, target, false, true, 0, false);
			if (!checkCanAfford || tiresourcesCost2.CanAfford(faction, 1f, null, float.PositiveInfinity))
			{
				list.Add(tiresourcesCost2);
			}
		}
		if (list.Count > 1)
		{
			list = list.OrderBy<TIResourcesCost, float>((TIResourcesCost x) => x.completionTime_days).ToList<TIResourcesCost>();
		}
		return list;
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x00048714 File Offset: 0x00046914
	public static TIResourcesCost GetCostFromSpace(TIGameState location, TIFactionState faction, bool substituteBoost = true)
	{
		FoundHabOperation foundHabOperation;
		if (location.isHabSiteState)
		{
			foundHabOperation = new FoundOutpostOperation();
		}
		else
		{
			foundHabOperation = new FoundPlatformOperation();
		}
		return foundHabOperation.CoreModule(faction.IsAlienFaction).CostFromSpace(faction, location, false, substituteBoost, 0, false);
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x00048750 File Offset: 0x00046950
	public static TIResourcesCost GetCostFromEarth(TIGameState location, TIFactionState faction, bool substituteBoost = true)
	{
		FoundHabOperation foundHabOperation;
		if (location.isHabSiteState)
		{
			foundHabOperation = new FoundOutpostOperation();
		}
		else
		{
			foundHabOperation = new FoundPlatformOperation();
		}
		return foundHabOperation.CoreModule(faction.IsAlienFaction).CostFromEarth(faction, location, false);
	}

	// Token: 0x04000E6E RID: 3694
	protected float deliveryDuration_days;
}
