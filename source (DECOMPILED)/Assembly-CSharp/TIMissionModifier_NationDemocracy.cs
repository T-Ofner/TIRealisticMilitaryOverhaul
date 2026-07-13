using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200021B RID: 539
public class TIMissionModifier_NationDemocracy : TIMissionModifier
{
	// Token: 0x06000730 RID: 1840 RVA: 0x00022AE8 File Offset: 0x00020CE8
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState != null)
		{
			return tinationState.democracy;
		}
		return 0f;
	}
}
