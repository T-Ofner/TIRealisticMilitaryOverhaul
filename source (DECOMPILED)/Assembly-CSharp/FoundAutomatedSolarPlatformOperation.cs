using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000311 RID: 785
public class FoundAutomatedSolarPlatformOperation : FoundAutomatedPlatformFromFleetOperation
{
	// Token: 0x06000CBB RID: 3259 RVA: 0x00040F52 File Offset: 0x0003F152
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundAutomatedSolarPlatform };
	}

	// Token: 0x06000CBC RID: 3260 RVA: 0x00040F61 File Offset: 0x0003F161
	public override int SortOrder()
	{
		return 17;
	}

	// Token: 0x06000CBD RID: 3261 RVA: 0x00040F65 File Offset: 0x0003F165
	public override List<string> AdditionalModules(bool alien)
	{
		if (!alien)
		{
			return new List<string> { "AutomatedSolarCollector", "AutomatedSupplyDepot" };
		}
		return new List<string> { "" };
	}

	// Token: 0x06000CBE RID: 3262 RVA: 0x00040F96 File Offset: 0x0003F196
	public override int GetTier()
	{
		return -1;
	}

	// Token: 0x06000CBF RID: 3263 RVA: 0x00040F9C File Offset: 0x0003F19C
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		if (base.ActorCanPerformOperation(actorState, target))
		{
			float num = 0f;
			foreach (string text in this.AdditionalModules(actorState.ref_faction.IsAlienFaction))
			{
				TIHabModuleTemplate tihabModuleTemplate = TemplateManager.Find<TIHabModuleTemplate>(text, false);
				num += (float)tihabModuleTemplate.ProspectivePower(actorState.ref_orbit);
			}
			return num >= 0f;
		}
		return false;
	}
}
