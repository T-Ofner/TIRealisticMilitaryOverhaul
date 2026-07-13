using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200021F RID: 543
public class TIMissionModifier_HappyElites : TIMissionModifier
{
	// Token: 0x06000738 RID: 1848 RVA: 0x00022BF0 File Offset: 0x00020DF0
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState != null && tinationState.corruption < tinationState.percentWeighttoPriority(PriorityType.Spoils))
		{
			return (tinationState.percentWeighttoPriority(PriorityType.Spoils) - tinationState.corruption) * 10f;
		}
		return 0f;
	}
}
