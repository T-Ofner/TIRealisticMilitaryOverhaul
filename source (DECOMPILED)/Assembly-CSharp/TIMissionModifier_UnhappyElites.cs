using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200021E RID: 542
public class TIMissionModifier_UnhappyElites : TIMissionModifier
{
	// Token: 0x06000736 RID: 1846 RVA: 0x00022B9C File Offset: 0x00020D9C
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState != null && tinationState.percentWeighttoPriority(PriorityType.Spoils) < tinationState.corruption)
		{
			return (tinationState.corruption - tinationState.percentWeighttoPriority(PriorityType.Spoils)) * 15f;
		}
		return 0f;
	}
}
