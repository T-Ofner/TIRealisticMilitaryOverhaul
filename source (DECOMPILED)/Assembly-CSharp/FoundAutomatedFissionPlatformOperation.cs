using System;
using System.Collections.Generic;

// Token: 0x02000312 RID: 786
public class FoundAutomatedFissionPlatformOperation : FoundAutomatedPlatformFromFleetOperation
{
	// Token: 0x06000CC1 RID: 3265 RVA: 0x00041030 File Offset: 0x0003F230
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundAutomatedFissionPlatform };
	}

	// Token: 0x06000CC2 RID: 3266 RVA: 0x0004103F File Offset: 0x0003F23F
	public override int SortOrder()
	{
		return 18;
	}

	// Token: 0x06000CC3 RID: 3267 RVA: 0x00041043 File Offset: 0x0003F243
	public override List<string> AdditionalModules(bool alien)
	{
		if (!alien)
		{
			return new List<string> { "AutomatedFissionPile", "AutomatedSupplyDepot" };
		}
		return new List<string> { "" };
	}

	// Token: 0x06000CC4 RID: 3268 RVA: 0x00041074 File Offset: 0x0003F274
	public override int GetTier()
	{
		return -1;
	}
}
