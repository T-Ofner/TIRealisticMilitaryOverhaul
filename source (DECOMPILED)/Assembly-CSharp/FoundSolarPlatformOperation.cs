using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000309 RID: 777
public class FoundSolarPlatformOperation : FoundRegularPlatformFromFleetOperation
{
	// Token: 0x06000C97 RID: 3223 RVA: 0x00040BA7 File Offset: 0x0003EDA7
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundSolarPlatform };
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x00040BB6 File Offset: 0x0003EDB6
	public override int SortOrder()
	{
		return 14;
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x00040BBA File Offset: 0x0003EDBA
	public override List<string> AdditionalModules(bool alien)
	{
		if (!alien)
		{
			return new List<string> { "SolarCollector", "ConstructionModule" };
		}
		return new List<string> { "AlienFusionPile", "AlienAssembler" };
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x00040BF8 File Offset: 0x0003EDF8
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
