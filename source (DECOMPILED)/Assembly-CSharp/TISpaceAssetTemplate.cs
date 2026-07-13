using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003E8 RID: 1000
public class TISpaceAssetTemplate : TISpaceObjectTemplate
{
	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x060013C4 RID: 5060 RVA: 0x0005CCE8 File Offset: 0x0005AEE8
	public TIOrbitState orbit
	{
		get
		{
			return GameStateManager.FindByTemplate<TIOrbitState>(this.orbitTemplateName, false);
		}
	}

	// Token: 0x0400119B RID: 4507
	public string orbitTemplateName;
}
