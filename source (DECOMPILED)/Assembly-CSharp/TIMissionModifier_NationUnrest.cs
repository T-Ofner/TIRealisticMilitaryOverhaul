using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000219 RID: 537
public class TIMissionModifier_NationUnrest : TIMissionModifier
{
	// Token: 0x0600072C RID: 1836 RVA: 0x00022A70 File Offset: 0x00020C70
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState != null)
		{
			return tinationState.unrest;
		}
		return 0f;
	}
}
