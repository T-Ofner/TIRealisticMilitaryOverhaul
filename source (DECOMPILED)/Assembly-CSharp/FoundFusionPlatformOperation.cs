using System;
using System.Collections.Generic;

// Token: 0x0200030B RID: 779
public class FoundFusionPlatformOperation : FoundRegularPlatformFromFleetOperation
{
	// Token: 0x06000CA0 RID: 3232 RVA: 0x00040CE3 File Offset: 0x0003EEE3
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundFusionPlatform };
	}

	// Token: 0x06000CA1 RID: 3233 RVA: 0x00040CF2 File Offset: 0x0003EEF2
	public override int SortOrder()
	{
		return 16;
	}

	// Token: 0x06000CA2 RID: 3234 RVA: 0x00040CF6 File Offset: 0x0003EEF6
	public override List<string> AdditionalModules(bool alien)
	{
		if (!alien)
		{
			return new List<string> { "FusionPile", "ConstructionModule" };
		}
		return new List<string> { "AlienFusionPile", "AlienAssembler" };
	}
}
