using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003F1 RID: 1009
public struct ArmorFacingTemplate
{
	// Token: 0x060014AE RID: 5294 RVA: 0x00065550 File Offset: 0x00063750
	public ArmorFacingTemplate(string materialName, int armorValue)
	{
		this.materialName = materialName;
		this.armorValue = armorValue;
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x060014AF RID: 5295 RVA: 0x00065560 File Offset: 0x00063760
	public TIShipArmorTemplate materialTemplate
	{
		get
		{
			return TemplateManager.Find<TIShipArmorTemplate>(this.materialName, false);
		}
	}

	// Token: 0x0400121A RID: 4634
	public string materialName;

	// Token: 0x0400121B RID: 4635
	public int armorValue;
}
