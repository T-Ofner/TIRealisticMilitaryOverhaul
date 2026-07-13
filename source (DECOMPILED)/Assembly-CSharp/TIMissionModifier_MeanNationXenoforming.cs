using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000229 RID: 553
public class TIMissionModifier_MeanNationXenoforming : TIMissionModifier_HideInCodex
{
	// Token: 0x0600074E RID: 1870 RVA: 0x00023012 File Offset: 0x00021212
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.MilestoneCompleted(CampaignMilestone.DetectXenoforming);
	}

	// Token: 0x0600074F RID: 1871 RVA: 0x0002301C File Offset: 0x0002121C
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIRegionState ref_region = target.ref_region;
		float num = 0f;
		if (ref_region != null)
		{
			foreach (TIRegionState tiregionState in ref_region.nation.regions)
			{
				num += tiregionState.xenoforming.AlienAttributeBonus();
			}
			return num / (float)ref_region.nation.regions.Count;
		}
		return num;
	}
}
