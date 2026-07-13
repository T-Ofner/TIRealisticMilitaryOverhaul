using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000315 RID: 789
public class FoundSolarOutpostOperation : FoundRegularOutpostFromFleetOperation
{
	// Token: 0x06000CCE RID: 3278 RVA: 0x00041342 File Offset: 0x0003F542
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundSolarOutpost };
	}

	// Token: 0x06000CCF RID: 3279 RVA: 0x00041351 File Offset: 0x0003F551
	public override int SortOrder()
	{
		return 19;
	}

	// Token: 0x06000CD0 RID: 3280 RVA: 0x00041355 File Offset: 0x0003F555
	public override List<string> AdditionalModules(bool alien)
	{
		if (!alien)
		{
			return new List<string> { "SolarCollector", "ConstructionModule" };
		}
		return new List<string> { "AlienFusionPile", "AlienAssembler" };
	}

	// Token: 0x06000CD1 RID: 3281 RVA: 0x00041394 File Offset: 0x0003F594
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		if (base.ActorCanPerformOperation(actorState, target))
		{
			float num = 0f;
			foreach (string text in this.AdditionalModules(actorState.ref_faction.IsAlienFaction))
			{
				TIHabModuleTemplate tihabModuleTemplate = TemplateManager.Find<TIHabModuleTemplate>(text, false);
				num += (float)tihabModuleTemplate.ProspectivePower(actorState.ref_spaceBody, actorState.ref_faction);
			}
			return num >= 0f;
		}
		return false;
	}
}
