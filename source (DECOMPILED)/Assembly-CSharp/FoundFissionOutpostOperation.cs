using System;
using System.Collections.Generic;

// Token: 0x02000316 RID: 790
public class FoundFissionOutpostOperation : FoundRegularOutpostFromFleetOperation
{
	// Token: 0x06000CD3 RID: 3283 RVA: 0x0004142C File Offset: 0x0003F62C
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundFissionOutpost };
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x0004143B File Offset: 0x0003F63B
	public override int SortOrder()
	{
		return 20;
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x0004143F File Offset: 0x0003F63F
	public override List<string> AdditionalModules(bool alien)
	{
		if (!alien)
		{
			return new List<string> { "FissionPile", "ConstructionModule" };
		}
		return new List<string> { "AlienFusionPile", "AlienAssembler" };
	}
}
