using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200022A RID: 554
public class TIMissionModifier_RegionXenoforming_AlienOnly : TIMissionModifier_HideInCodex
{
	// Token: 0x06000751 RID: 1873 RVA: 0x000230B0 File Offset: 0x000212B0
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.MilestoneCompleted(CampaignMilestone.DetectXenoforming);
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x000230BC File Offset: 0x000212BC
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIFactionState faction = attackingCouncilor.faction;
		TIRegionState ref_region = target.ref_region;
		if (ref_region != null && faction.ideology.alien)
		{
			return ref_region.xenoforming.AlienAttributeBonus();
		}
		return 0f;
	}
}
