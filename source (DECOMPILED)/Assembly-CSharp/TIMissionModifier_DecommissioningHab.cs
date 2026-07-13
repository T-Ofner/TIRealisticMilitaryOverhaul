using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200024B RID: 587
public class TIMissionModifier_DecommissioningHab : TIMissionModifier
{
	// Token: 0x0600079B RID: 1947 RVA: 0x000243F0 File Offset: 0x000225F0
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target.isHabState && target.ref_hab.decommissioning)
		{
			return -100f;
		}
		return 0f;
	}
}
