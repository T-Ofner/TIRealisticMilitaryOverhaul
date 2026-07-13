using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003F3 RID: 1011
public struct ModuleDataTemplateEntry
{
	// Token: 0x17000310 RID: 784
	// (get) Token: 0x060014B1 RID: 5297 RVA: 0x0006557E File Offset: 0x0006377E
	public TIShipPartTemplate moduleTemplate
	{
		get
		{
			return TemplateManager.Find<TIShipPartTemplate>(this.moduleName, true);
		}
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x0006558C File Offset: 0x0006378C
	public ModuleDataTemplateEntry(TIShipPartTemplate part, int slot)
	{
		this.moduleName = part.dataName;
		this.slot = slot;
	}

	// Token: 0x0400121E RID: 4638
	public string moduleName;

	// Token: 0x0400121F RID: 4639
	public int slot;
}
