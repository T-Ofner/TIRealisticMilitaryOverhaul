using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200021A RID: 538
public class TIMissionModifier_NationStability : TIMissionModifier
{
	// Token: 0x0600072E RID: 1838 RVA: 0x00022AA8 File Offset: 0x00020CA8
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState != null)
		{
			return 10f - tinationState.unrest;
		}
		return 0f;
	}
}
