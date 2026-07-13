using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000314 RID: 788
public abstract class FoundRegularOutpostFromFleetOperation : FoundOutpostFromFleetOperation
{
	// Token: 0x06000CCC RID: 3276 RVA: 0x0004131E File Offset: 0x0003F51E
	public override TIHabModuleTemplate CoreModule(bool alien)
	{
		if (!alien)
		{
			return TemplateManager.Find<TIHabModuleTemplate>("OutpostCore", false);
		}
		return TemplateManager.Find<TIHabModuleTemplate>("AlienOutpostCore", false);
	}
}
