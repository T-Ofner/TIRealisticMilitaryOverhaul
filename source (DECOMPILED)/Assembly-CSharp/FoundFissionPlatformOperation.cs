using System;
using System.Collections.Generic;

// Token: 0x0200030A RID: 778
public class FoundFissionPlatformOperation : FoundRegularPlatformFromFleetOperation
{
	// Token: 0x06000C9C RID: 3228 RVA: 0x00040C8C File Offset: 0x0003EE8C
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundFissionPlatform };
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x00040C9B File Offset: 0x0003EE9B
	public override int SortOrder()
	{
		return 15;
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x00040C9F File Offset: 0x0003EE9F
	public override List<string> AdditionalModules(bool alien)
	{
		if (!alien)
		{
			return new List<string> { "FissionPile", "ConstructionModule" };
		}
		return new List<string> { "AlienFusionPile", "AlienAssembler" };
	}
}
