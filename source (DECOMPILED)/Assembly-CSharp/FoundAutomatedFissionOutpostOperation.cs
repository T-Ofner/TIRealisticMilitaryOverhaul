using System;
using System.Collections.Generic;

// Token: 0x0200031A RID: 794
public class FoundAutomatedFissionOutpostOperation : FoundAutomatedOutpostFromFleetOperation
{
	// Token: 0x06000CE3 RID: 3299 RVA: 0x000415E8 File Offset: 0x0003F7E8
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundAutomatedFissionOutpost };
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x000415F7 File Offset: 0x0003F7F7
	public override int SortOrder()
	{
		return 23;
	}

	// Token: 0x06000CE5 RID: 3301 RVA: 0x000415FB File Offset: 0x0003F7FB
	public override List<string> AdditionalModules(bool alien)
	{
		if (!alien)
		{
			return new List<string> { "AutomatedFissionPile", "AutomatedFissionPile", "AutomatedMiningComplex" };
		}
		return new List<string> { "" };
	}

	// Token: 0x06000CE6 RID: 3302 RVA: 0x00041637 File Offset: 0x0003F837
	public override int GetTier()
	{
		return -1;
	}
}
