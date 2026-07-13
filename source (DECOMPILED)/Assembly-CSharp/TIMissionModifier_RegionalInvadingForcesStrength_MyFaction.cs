using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000221 RID: 545
public class TIMissionModifier_RegionalInvadingForcesStrength_MyFaction : TIMissionModifier
{
	// Token: 0x0600073C RID: 1852 RVA: 0x00022D28 File Offset: 0x00020F28
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		TIFactionState faction = attackingCouncilor.faction;
		TIRegionState ref_region = target.ref_region;
		if (ref_region != null)
		{
			foreach (TIArmyState tiarmyState in ref_region.FilteredArmiesPresent(false, false, true, false, false))
			{
				if (tiarmyState.faction == faction)
				{
					num += tiarmyState.GetEffectiveCombatStrength();
				}
			}
		}
		return Mathf.Max(num, 0f);
	}
}
