using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200021C RID: 540
public class TIMissionModifier_NationEducation : TIMissionModifier
{
	// Token: 0x06000732 RID: 1842 RVA: 0x00022B20 File Offset: 0x00020D20
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState != null)
		{
			return tinationState.education;
		}
		return 0f;
	}
}
