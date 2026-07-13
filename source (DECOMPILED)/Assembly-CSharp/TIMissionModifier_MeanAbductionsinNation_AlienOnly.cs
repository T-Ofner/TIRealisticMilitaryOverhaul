using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200022F RID: 559
public class TIMissionModifier_MeanAbductionsinNation_AlienOnly : TIMissionModifier_HideInCodex
{
	// Token: 0x06000760 RID: 1888 RVA: 0x00023313 File Offset: 0x00021513
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.CanDetectAbductions;
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x0002331C File Offset: 0x0002151C
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		TIFactionState faction = attackingCouncilor.faction;
		TIRegionState ref_region = target.ref_region;
		if (faction.ideology.alien && ref_region != null)
		{
			foreach (TIRegionState tiregionState in ref_region.nation.regions)
			{
				num += tiregionState.GetAbductionsMissionBonusFromRegion();
			}
			return num / (float)ref_region.nation.regions.Count;
		}
		return num;
	}
}
