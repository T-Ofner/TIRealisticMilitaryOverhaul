using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200030E RID: 782
public class FoundAlienSurveillanceOrbital : FoundAlienSurveillanceHab
{
	// Token: 0x06000CAD RID: 3245 RVA: 0x00040DA6 File Offset: 0x0003EFA6
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.FoundSurveillanceOrbital };
	}

	// Token: 0x06000CAE RID: 3246 RVA: 0x00040DB5 File Offset: 0x0003EFB5
	public override int SortOrder()
	{
		return 18;
	}

	// Token: 0x06000CAF RID: 3247 RVA: 0x00040DB9 File Offset: 0x0003EFB9
	public override int GetTier()
	{
		return 2;
	}

	// Token: 0x06000CB0 RID: 3248 RVA: 0x00040DBC File Offset: 0x0003EFBC
	public override TIHabModuleTemplate CoreModule(bool alien = true)
	{
		return TemplateManager.Find<TIHabModuleTemplate>("AlienOrbitalCore", false);
	}

	// Token: 0x06000CB1 RID: 3249 RVA: 0x00040DCC File Offset: 0x0003EFCC
	public override List<string> AdditionalModules(bool alien = true)
	{
		return new List<string>
		{
			"AlienFusionReactorArray", "AlienFusionReactorArray", "AlienFusionReactorArray", "AlienFusionReactorArray", "AlienSurveillanceArray", "AlienLayeredDefenseArray", "AlienLayeredDefenseArray", "AlienLayeredDefenseArray", "AlienSurveillanceArray", "AlienGarrison",
			"AlienGarrison", "AlienGarrison"
		};
	}
}
