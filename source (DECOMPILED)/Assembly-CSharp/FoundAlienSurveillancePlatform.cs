using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200030D RID: 781
public class FoundAlienSurveillancePlatform : FoundAlienSurveillanceHab
{
	// Token: 0x06000CA7 RID: 3239 RVA: 0x00040D48 File Offset: 0x0003EF48
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundSurveillancePlatform };
	}

	// Token: 0x06000CA8 RID: 3240 RVA: 0x00040D57 File Offset: 0x0003EF57
	public override int SortOrder()
	{
		return 17;
	}

	// Token: 0x06000CA9 RID: 3241 RVA: 0x00040D5B File Offset: 0x0003EF5B
	public override int GetTier()
	{
		return 1;
	}

	// Token: 0x06000CAA RID: 3242 RVA: 0x00040D5E File Offset: 0x0003EF5E
	public override TIHabModuleTemplate CoreModule(bool alien = true)
	{
		return TemplateManager.Find<TIHabModuleTemplate>("AlienPlatformCore", false);
	}

	// Token: 0x06000CAB RID: 3243 RVA: 0x00040D6B File Offset: 0x0003EF6B
	public override List<string> AdditionalModules(bool alien = true)
	{
		return new List<string> { "AlienFusionPile", "AlienObservationPost", "AlienFusionPile", "AlienPointDefenseArray" };
	}
}
