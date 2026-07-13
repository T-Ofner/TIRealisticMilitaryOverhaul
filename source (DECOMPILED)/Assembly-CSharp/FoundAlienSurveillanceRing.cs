using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200030F RID: 783
public class FoundAlienSurveillanceRing : FoundAlienSurveillanceHab
{
	// Token: 0x06000CB3 RID: 3251 RVA: 0x00040E6A File Offset: 0x0003F06A
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundSurveillanceRing };
	}

	// Token: 0x06000CB4 RID: 3252 RVA: 0x00040E79 File Offset: 0x0003F079
	public override int SortOrder()
	{
		return 19;
	}

	// Token: 0x06000CB5 RID: 3253 RVA: 0x00040E7D File Offset: 0x0003F07D
	public override int GetTier()
	{
		return 3;
	}

	// Token: 0x06000CB6 RID: 3254 RVA: 0x00040E80 File Offset: 0x0003F080
	public override TIHabModuleTemplate CoreModule(bool alien = true)
	{
		return TemplateManager.Find<TIHabModuleTemplate>("AlienRingCore", false);
	}

	// Token: 0x06000CB7 RID: 3255 RVA: 0x00040E90 File Offset: 0x0003F090
	public override List<string> AdditionalModules(bool alien = true)
	{
		return new List<string>
		{
			"AlienFusionReactorFarm", "AlienFusionReactorFarm", "AlienFusionReactorFarm", "AlienBattlestations", "AlienWatchtower", "AlienBattlestations", "AlienBattlestations", "AlienBattlestations", "AlienWatchtower", "AlienCitadel",
			"AlienGarrison", "AlienGarrison"
		};
	}
}
