using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000224 RID: 548
public class TIMissionModifier_RegionPopulationDensity : TIMissionModifier
{
	// Token: 0x06000742 RID: 1858 RVA: 0x00022E94 File Offset: 0x00021094
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIRegionState ref_region = target.ref_region;
		float num = 0f;
		if (ref_region != null)
		{
			num = Mathf.Pow(ref_region.populationInMillions, 0.33f);
			if (ref_region.terrain == TerrainType.Rugged)
			{
				num /= 2f;
			}
			if (ref_region.coreEconomicRegion)
			{
				num *= 1.5f;
			}
		}
		return num;
	}
}
