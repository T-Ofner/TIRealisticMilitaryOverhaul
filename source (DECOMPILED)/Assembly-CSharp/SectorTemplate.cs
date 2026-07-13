using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000365 RID: 869
public struct SectorTemplate
{
	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x00051AA8 File Offset: 0x0004FCA8
	public TIHabModuleTemplate[] habModules
	{
		get
		{
			TIHabModuleTemplate[] array = new TIHabModuleTemplate[this.habModuleNames.Length];
			for (int i = 0; i < this.habModuleNames.Length; i++)
			{
				if (string.IsNullOrEmpty(this.habModuleNames[i]))
				{
					array[i] = null;
				}
				else
				{
					array[i] = TemplateManager.Find<TIHabModuleTemplate>(this.habModuleNames[i], false);
				}
			}
			return array;
		}
	}

	// Token: 0x04000FC0 RID: 4032
	public string faction;

	// Token: 0x04000FC1 RID: 4033
	public string[] habModuleNames;
}
