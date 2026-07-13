using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000217 RID: 535
public class TIMissionModifier_NationCohesion : TIMissionModifier
{
	// Token: 0x06000728 RID: 1832 RVA: 0x000229F8 File Offset: 0x00020BF8
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState != null)
		{
			return tinationState.cohesion;
		}
		return 0f;
	}
}
