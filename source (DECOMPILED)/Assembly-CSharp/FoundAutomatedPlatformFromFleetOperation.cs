using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000310 RID: 784
public abstract class FoundAutomatedPlatformFromFleetOperation : FoundPlatformFromFleetOperation
{
	// Token: 0x06000CB9 RID: 3257 RVA: 0x00040F2E File Offset: 0x0003F12E
	public override TIHabModuleTemplate CoreModule(bool alien)
	{
		if (!alien)
		{
			return TemplateManager.Find<TIHabModuleTemplate>("AutomatedPlatformCore", false);
		}
		return TemplateManager.Find<TIHabModuleTemplate>("AlienPlatformCore", false);
	}
}
