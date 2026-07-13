using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200022B RID: 555
public class TIMissionModifier_MeanNationXenoforming_AlienOnly : TIMissionModifier_HideInCodex
{
	// Token: 0x06000754 RID: 1876 RVA: 0x00023106 File Offset: 0x00021306
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.MilestoneCompleted(CampaignMilestone.DetectXenoforming);
	}

	// Token: 0x06000755 RID: 1877 RVA: 0x00023110 File Offset: 0x00021310
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIFactionState faction = attackingCouncilor.faction;
		TIRegionState ref_region = target.ref_region;
		float num = 0f;
		if (ref_region != null && faction.ideology.alien)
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
