using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000318 RID: 792
public abstract class FoundAutomatedOutpostFromFleetOperation : FoundOutpostFromFleetOperation
{
	// Token: 0x06000CDB RID: 3291 RVA: 0x000414DA File Offset: 0x0003F6DA
	public override TIHabModuleTemplate CoreModule(bool alien)
	{
		if (!alien)
		{
			return TemplateManager.Find<TIHabModuleTemplate>("AutomatedOutpostCore", false);
		}
		return TemplateManager.Find<TIHabModuleTemplate>("AlienOutpostCore", false);
	}
}
