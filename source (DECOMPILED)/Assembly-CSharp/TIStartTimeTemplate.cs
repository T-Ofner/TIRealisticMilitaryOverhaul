using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000351 RID: 849
public class TIStartTimeTemplate : TIDataTemplate
{
	// Token: 0x06000EE5 RID: 3813 RVA: 0x0004A3A8 File Offset: 0x000485A8
	public override TIGameState CreateGameState()
	{
		return base.CreateGameState() ?? GameStateManager.CreateNewGameState<TITimeState>();
	}

	// Token: 0x06000EE6 RID: 3814 RVA: 0x0004A3B9 File Offset: 0x000485B9
	public TIRegionState InitialCrashdownRegion()
	{
		if (!string.IsNullOrEmpty(this.initialCrashdownRegionTemplateName))
		{
			return GameStateManager.FindByTemplate<TIRegionState>(this.initialCrashdownRegionTemplateName, false);
		}
		return null;
	}

	// Token: 0x04000EB2 RID: 3762
	public int year;

	// Token: 0x04000EB3 RID: 3763
	public int month;

	// Token: 0x04000EB4 RID: 3764
	public int day;

	// Token: 0x04000EB5 RID: 3765
	public int hour;

	// Token: 0x04000EB6 RID: 3766
	public int minute;

	// Token: 0x04000EB7 RID: 3767
	public int second;

	// Token: 0x04000EB8 RID: 3768
	public float bonusMoney;

	// Token: 0x04000EB9 RID: 3769
	public float bonusInfluence;

	// Token: 0x04000EBA RID: 3770
	public float bonusOps;

	// Token: 0x04000EBB RID: 3771
	public float bonusBoost;

	// Token: 0x04000EBC RID: 3772
	public int bonusMissionControl;

	// Token: 0x04000EBD RID: 3773
	public float bonusWater;

	// Token: 0x04000EBE RID: 3774
	public float bonusVolatiles;

	// Token: 0x04000EBF RID: 3775
	public float bonusMetals;

	// Token: 0x04000EC0 RID: 3776
	public float bonusNobles;

	// Token: 0x04000EC1 RID: 3777
	public float bonusFissiles;

	// Token: 0x04000EC2 RID: 3778
	public float bonusAntimatter;

	// Token: 0x04000EC3 RID: 3779
	public float bonusExotics;

	// Token: 0x04000EC4 RID: 3780
	public string initialCrashdownRegionTemplateName;

	// Token: 0x04000EC5 RID: 3781
	public float initialAtmosphericCO2_ppm = 280f;

	// Token: 0x04000EC6 RID: 3782
	public float initialAtmosphericCH4_ppm = 0.75f;

	// Token: 0x04000EC7 RID: 3783
	public float initialAtmosphericN2O_ppm = 0.27f;

	// Token: 0x04000EC8 RID: 3784
	public float initialStratosphericAerosols_ppm;

	// Token: 0x04000EC9 RID: 3785
	public float initialGlobalSeaLevelAnomaly_cm;

	// Token: 0x04000ECA RID: 3786
	public float globalStartingGDPScaling = 1f;

	// Token: 0x04000ECB RID: 3787
	public bool distributeFactionlessHabsAndFleets = true;

	// Token: 0x04000ECC RID: 3788
	public int? initialLooseNukes;

	// Token: 0x04000ECD RID: 3789
	public string[] startingTechs;

	// Token: 0x04000ECE RID: 3790
	public List<string> globalTechsCompleted = new List<string>();

	// Token: 0x04000ECF RID: 3791
	public List<string> projectsCompleted = new List<string>();

	// Token: 0x04000ED0 RID: 3792
	public List<string> startingShipDesigns = new List<string>();

	// Token: 0x04000ED1 RID: 3793
	public List<string> startingSurveyedSpaceBodies = new List<string>();

	// Token: 0x04000ED2 RID: 3794
	public List<string> startingAlienCouncilorFleets = new List<string>();
}
