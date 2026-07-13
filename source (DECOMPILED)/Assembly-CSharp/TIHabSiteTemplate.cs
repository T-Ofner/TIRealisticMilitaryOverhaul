using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000363 RID: 867
public class TIHabSiteTemplate : TIDataTemplate
{
	// Token: 0x06000FAC RID: 4012 RVA: 0x00051790 File Offset: 0x0004F990
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TIHabSiteState>();
		}
		return tigameState;
	}

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x06000FAD RID: 4013 RVA: 0x000517B4 File Offset: 0x0004F9B4
	public TIMiningProfileTemplate miningProfile
	{
		get
		{
			return TemplateManager.Find<TIMiningProfileTemplate>(this.miningProfileName, false);
		}
	}

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x06000FAE RID: 4014 RVA: 0x000517C2 File Offset: 0x0004F9C2
	public TISpaceBodyState parentBody
	{
		get
		{
			return GameStateManager.FindByTemplate<TISpaceBodyState>(this.parentBodyName, false);
		}
	}

	// Token: 0x04000FB4 RID: 4020
	public string parentBodyName;

	// Token: 0x04000FB5 RID: 4021
	public int x;

	// Token: 0x04000FB6 RID: 4022
	public int y;

	// Token: 0x04000FB7 RID: 4023
	public float? latitude;

	// Token: 0x04000FB8 RID: 4024
	public float? longitude;

	// Token: 0x04000FB9 RID: 4025
	public string miningProfileName;

	// Token: 0x04000FBA RID: 4026
	public string backgroundPath;
}
