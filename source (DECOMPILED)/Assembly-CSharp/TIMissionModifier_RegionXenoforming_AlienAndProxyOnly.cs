using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200022C RID: 556
public class TIMissionModifier_RegionXenoforming_AlienAndProxyOnly : TIMissionModifier_HideInCodex
{
	// Token: 0x06000757 RID: 1879 RVA: 0x000231B8 File Offset: 0x000213B8
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.MilestoneCompleted(CampaignMilestone.DetectXenoforming);
	}

	// Token: 0x06000758 RID: 1880 RVA: 0x000231C4 File Offset: 0x000213C4
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIFactionState faction = attackingCouncilor.faction;
		TIRegionState ref_region = target.ref_region;
		if (ref_region != null && (faction.IsAlienProxy || faction.IsAlienFaction))
		{
			return ref_region.xenoforming.AlienAttributeBonus();
		}
		return 0f;
	}
}
