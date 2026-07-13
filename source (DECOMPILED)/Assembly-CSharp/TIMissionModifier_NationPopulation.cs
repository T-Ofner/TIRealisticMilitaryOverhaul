using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200021D RID: 541
public class TIMissionModifier_NationPopulation : TIMissionModifier
{
	// Token: 0x06000734 RID: 1844 RVA: 0x00022B58 File Offset: 0x00020D58
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState != null)
		{
			return Mathf.Pow(tinationState.population_Millions, 0.4f);
		}
		return 0f;
	}
}
