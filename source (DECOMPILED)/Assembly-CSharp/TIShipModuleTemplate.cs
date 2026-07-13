using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003C6 RID: 966
public abstract class TIShipModuleTemplate : TIShipPartTemplate
{
	// Token: 0x06001258 RID: 4696 RVA: 0x00058040 File Offset: 0x00056240
	public override float buildMass_tons(float value1 = 0f, float value2 = 0f, float value3 = 0f, float value4 = 0f, bool bValue = false)
	{
		return this.mass_tons;
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x00058048 File Offset: 0x00056248
	public override TIResourcesCost buildCost(float value = 0f, float value2 = 0f)
	{
		TIResourcesCost tiresourcesCost = new TIResourcesCost();
		tiresourcesCost.SumCosts_NoDuration(this.weightedBuildMaterials.ToResourcesCost(this.buildMass_tons(value, value2, 0f, 0f, false) * TemplateManager.global.spaceResourceToTons));
		return tiresourcesCost;
	}

	// Token: 0x0400109A RID: 4250
	public float mass_tons;
}
