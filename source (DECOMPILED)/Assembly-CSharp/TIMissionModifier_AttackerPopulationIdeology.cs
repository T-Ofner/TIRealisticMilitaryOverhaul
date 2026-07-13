using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000201 RID: 513
public class TIMissionModifier_AttackerPopulationIdeology : TIMissionModifier
{
	// Token: 0x060006F6 RID: 1782 RVA: 0x00021C6C File Offset: 0x0001FE6C
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState != null)
		{
			num = (10f + tinationState.democracy) * tinationState.GetPublicOpinionOfFaction(attackingCouncilor.faction.ideology);
		}
		return num;
	}
}
