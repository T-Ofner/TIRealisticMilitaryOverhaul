using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000259 RID: 601
public class TIMissionResolution_Automatic : TIMissionResolution
{
	// Token: 0x170000FF RID: 255
	// (get) Token: 0x060007BF RID: 1983 RVA: 0x00024856 File Offset: 0x00022A56
	public override bool automaticSuccess
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x00024859 File Offset: 0x00022A59
	public override float GetSuccessChance(TIMissionTemplate mission, TICouncilorState councilor = null, TIGameState target = null, float resourcesSpent = 0f, bool reValidateTarget = false)
	{
		return 1f;
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x00024860 File Offset: 0x00022A60
	public override TIMissionResult GetMissionOutcome(TIMissionTemplate mission, TICouncilorState councilor = null, TIGameState target = null, float resourcesSpent = 0f)
	{
		return new TIMissionResult
		{
			roll = 0f,
			outcome = TIMissionOutcome.Success
		};
	}
}
