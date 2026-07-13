using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200022D RID: 557
public class TIMissionModifier_MeanNationXenoforming_AlienAndProxyOnly : TIMissionModifier_HideInCodex
{
	// Token: 0x0600075A RID: 1882 RVA: 0x00023211 File Offset: 0x00021411
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.MilestoneCompleted(CampaignMilestone.DetectXenoforming);
	}

	// Token: 0x0600075B RID: 1883 RVA: 0x0002321C File Offset: 0x0002141C
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIFactionState faction = attackingCouncilor.faction;
		TIRegionState ref_region = target.ref_region;
		float num = 0f;
		if (ref_region != null && (faction.IsAlienProxy || faction.IsAlienFaction))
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
