using System;
using System.Collections.Generic;

// Token: 0x02000317 RID: 791
public class FoundFusionOutpostOperation : FoundRegularOutpostFromFleetOperation
{
	// Token: 0x06000CD7 RID: 3287 RVA: 0x00041483 File Offset: 0x0003F683
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundFusionOutpost };
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x00041492 File Offset: 0x0003F692
	public override int SortOrder()
	{
		return 21;
	}

	// Token: 0x06000CD9 RID: 3289 RVA: 0x00041496 File Offset: 0x0003F696
	public override List<string> AdditionalModules(bool alien)
	{
		if (!alien)
		{
			return new List<string> { "FusionPile", "ConstructionModule" };
		}
		return new List<string> { "AlienFusionPile", "AlienAssembler" };
	}
}
