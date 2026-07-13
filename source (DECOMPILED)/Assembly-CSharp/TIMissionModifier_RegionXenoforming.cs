using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000228 RID: 552
public class TIMissionModifier_RegionXenoforming : TIMissionModifier_HideInCodex
{
	// Token: 0x0600074B RID: 1867 RVA: 0x00022FD0 File Offset: 0x000211D0
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.MilestoneCompleted(CampaignMilestone.DetectXenoforming);
	}

	// Token: 0x0600074C RID: 1868 RVA: 0x00022FDC File Offset: 0x000211DC
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIRegionState ref_region = target.ref_region;
		if (ref_region != null)
		{
			return ref_region.xenoforming.AlienAttributeBonus();
		}
		return 0f;
	}
}
