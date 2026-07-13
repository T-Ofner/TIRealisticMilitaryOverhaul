using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003F4 RID: 1012
public class ModuleDataEntry
{
	// Token: 0x17000311 RID: 785
	// (get) Token: 0x060014B3 RID: 5299 RVA: 0x000655A1 File Offset: 0x000637A1
	// (set) Token: 0x060014B4 RID: 5300 RVA: 0x000655A9 File Offset: 0x000637A9
	public string moduleTemplateName { get; private set; }

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x060014B5 RID: 5301 RVA: 0x000655B2 File Offset: 0x000637B2
	// (set) Token: 0x060014B6 RID: 5302 RVA: 0x000655BA File Offset: 0x000637BA
	public int slotIndex { get; private set; }

	// Token: 0x060014B7 RID: 5303 RVA: 0x000655C3 File Offset: 0x000637C3
	public ModuleDataEntry(TIShipPartTemplate moduleTemplate, int slotIndex)
	{
		this.moduleTemplateName = moduleTemplate.dataName;
		this.cachedModuleTemplate = moduleTemplate;
		this.slotIndex = slotIndex;
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x000655E5 File Offset: 0x000637E5
	public ModuleDataEntry()
	{
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x000655ED File Offset: 0x000637ED
	public void CorrectBrokenSlot(int correctIndex)
	{
		this.slotIndex = correctIndex;
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x000655F8 File Offset: 0x000637F8
	public override bool Equals(object obj)
	{
		ModuleDataEntry moduleDataEntry = (ModuleDataEntry)obj;
		return moduleDataEntry != null && this.moduleTemplateName == moduleDataEntry.moduleTemplateName && this.slotIndex == moduleDataEntry.slotIndex;
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x00065634 File Offset: 0x00063834
	public override int GetHashCode()
	{
		return new ValueTuple<string, int>(this.moduleTemplateName, this.slotIndex).GetHashCode();
	}

	// Token: 0x17000313 RID: 787
	// (get) Token: 0x060014BC RID: 5308 RVA: 0x00065660 File Offset: 0x00063860
	public TIShipPartTemplate moduleTemplate
	{
		get
		{
			if (this.cachedModuleTemplate == null)
			{
				this.cachedModuleTemplate = TemplateManager.Find<TIShipPartTemplate>(this.moduleTemplateName, true);
			}
			return this.cachedModuleTemplate;
		}
	}

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x060014BD RID: 5309 RVA: 0x00065682 File Offset: 0x00063882
	public TIShipWeaponTemplate weaponTemplate
	{
		get
		{
			return this.moduleTemplate.ref_weapon;
		}
	}

	// Token: 0x04001222 RID: 4642
	private TIShipPartTemplate cachedModuleTemplate;
}
