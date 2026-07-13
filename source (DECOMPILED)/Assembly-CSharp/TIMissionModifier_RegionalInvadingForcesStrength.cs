using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000222 RID: 546
public class TIMissionModifier_RegionalInvadingForcesStrength : TIMissionModifier
{
	// Token: 0x0600073E RID: 1854 RVA: 0x00022DC4 File Offset: 0x00020FC4
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		TIRegionState ref_region = target.ref_region;
		if (ref_region != null)
		{
			foreach (TIArmyState tiarmyState in ref_region.FilteredArmiesPresent(false, false, true, false, false))
			{
				num += tiarmyState.GetEffectiveCombatStrength();
			}
		}
		return Mathf.Max(num, 0f);
	}
}
