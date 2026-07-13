using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000223 RID: 547
public class TIMissionModifier_RegionalOccupation : TIMissionModifier
{
	// Token: 0x06000740 RID: 1856 RVA: 0x00022E48 File Offset: 0x00021048
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		TIRegionState ref_region = target.ref_region;
		if (ref_region != null)
		{
			TINationState tinationState;
			List<TINationState> list;
			num += ref_region.GetHighestWarAllianceOccupationValue(out tinationState, out list) * 10f;
		}
		return Mathf.Max(num, 0f);
	}
}
