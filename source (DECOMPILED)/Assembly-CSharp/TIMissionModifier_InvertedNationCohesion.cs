using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000218 RID: 536
public class TIMissionModifier_InvertedNationCohesion : TIMissionModifier
{
	// Token: 0x0600072A RID: 1834 RVA: 0x00022A30 File Offset: 0x00020C30
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState != null)
		{
			return 10f - tinationState.cohesion;
		}
		return 0f;
	}
}
