using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000319 RID: 793
public class FoundAutomatedSolarOutpostOperation : FoundAutomatedOutpostFromFleetOperation
{
	// Token: 0x06000CDD RID: 3293 RVA: 0x000414FE File Offset: 0x0003F6FE
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundAutomatedSolarOutpost };
	}

	// Token: 0x06000CDE RID: 3294 RVA: 0x0004150D File Offset: 0x0003F70D
	public override int SortOrder()
	{
		return 22;
	}

	// Token: 0x06000CDF RID: 3295 RVA: 0x00041511 File Offset: 0x0003F711
	public override List<string> AdditionalModules(bool alien)
	{
		if (!alien)
		{
			return new List<string> { "AutomatedSolarCollector", "AutomatedSolarCollector", "AutomatedMiningComplex" };
		}
		return new List<string> { "" };
	}

	// Token: 0x06000CE0 RID: 3296 RVA: 0x0004154D File Offset: 0x0003F74D
	public override int GetTier()
	{
		return -1;
	}

	// Token: 0x06000CE1 RID: 3297 RVA: 0x00041550 File Offset: 0x0003F750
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
