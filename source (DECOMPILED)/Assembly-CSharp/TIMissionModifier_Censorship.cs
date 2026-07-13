using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000225 RID: 549
public class TIMissionModifier_Censorship : TIMissionModifier
{
	// Token: 0x06000744 RID: 1860 RVA: 0x00022EF4 File Offset: 0x000210F4
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState;
		if (target.isCouncilorState)
		{
			tinationState = TIMissionPhaseState.CouncilorLastKnownLocation(attackingCouncilor.faction, target.ref_councilor).ref_nation;
		}
		else
		{
			tinationState = target.ref_nation;
		}
		if (tinationState.democracy > 5f || tinationState.FactionHasControlPoint(attackingCouncilor.faction))
		{
			return 0f;
		}
		if (tinationState.alienNation && attackingCouncilor.faction.permanentAlly(tinationState.executiveFaction))
		{
			return 0f;
		}
		return 5f / Mathf.Max(tinationState.democracy, 0.5f);
	}
}
