using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000308 RID: 776
public abstract class FoundRegularPlatformFromFleetOperation : FoundPlatformFromFleetOperation
{
	// Token: 0x06000C95 RID: 3221 RVA: 0x00040B83 File Offset: 0x0003ED83
	public override TIHabModuleTemplate CoreModule(bool alien)
	{
		if (!alien)
		{
			return TemplateManager.Find<TIHabModuleTemplate>("PlatformCore", false);
		}
		return TemplateManager.Find<TIHabModuleTemplate>("AlienPlatformCore", false);
	}
}
