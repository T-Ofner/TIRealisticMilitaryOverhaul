using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000298 RID: 664
public class TIArmyTemplate : TIDataTemplate
{
	// Token: 0x0600091B RID: 2331 RVA: 0x0002C550 File Offset: 0x0002A750
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TIArmyState>();
		}
		return tigameState;
	}

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x0600091C RID: 2332 RVA: 0x0002C574 File Offset: 0x0002A774
	public TIRegionState startRegion
	{
		get
		{
			TIRegionState tiregionState = GameStateManager.FindByTemplate<TIRegionState>(this.startRegionStr, false);
			if (tiregionState != null)
			{
				return tiregionState;
			}
			Log.Error("Bad start region string " + this.startRegionStr + " for " + base.dataName, Array.Empty<object>());
			return null;
		}
	}

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x0600091D RID: 2333 RVA: 0x0002C5C0 File Offset: 0x0002A7C0
	public TIRegionState homeRegion
	{
		get
		{
			TIRegionState tiregionState = GameStateManager.FindByTemplate<TIRegionState>(this.homeRegionStr, false);
			if (tiregionState != null)
			{
				return tiregionState;
			}
			Log.Error("Bad start region string " + this.homeRegionStr + " for " + base.dataName, Array.Empty<object>());
			return null;
		}
	}

	// Token: 0x0400073D RID: 1853
	public string startRegionStr;

	// Token: 0x0400073E RID: 1854
	public string homeRegionStr;

	// Token: 0x0400073F RID: 1855
	public DeploymentType deploymentType;

	// Token: 0x04000740 RID: 1856
	public ArmyType armyType;

	// Token: 0x04000741 RID: 1857
	public float startingStrength;
}
