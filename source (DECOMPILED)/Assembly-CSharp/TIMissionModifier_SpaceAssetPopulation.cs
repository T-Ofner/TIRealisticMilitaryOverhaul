using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200024A RID: 586
public class TIMissionModifier_SpaceAssetPopulation : TIMissionModifier
{
	// Token: 0x06000799 RID: 1945 RVA: 0x00024380 File Offset: 0x00022580
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target.isHabState)
		{
			if (target.ref_hab.decommissioning)
			{
				return 0f;
			}
			return Mathf.Pow((float)target.ref_hab.crew, 0.33f);
		}
		else
		{
			if (target.isSpaceShipState)
			{
				return Mathf.Pow((float)target.ref_ship.template.crewBillets, 0.5f);
			}
			return 0f;
		}
	}
}
