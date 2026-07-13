using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000230 RID: 560
public class TIMissionModifier_IdeologicalDistance : TIMissionModifier
{
	// Token: 0x06000763 RID: 1891 RVA: 0x000233BC File Offset: 0x000215BC
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIFactionIdeologyTemplate ideology = attackingCouncilor.faction.ideology;
		TIFactionIdeologyTemplate tifactionIdeologyTemplate = GameStateManager.UndecidedIdeology();
		if (target.ref_faction != null)
		{
			tifactionIdeologyTemplate = target.ref_faction.ideology;
		}
		return TINationState.GetIdeologicalDistance(ideology, tifactionIdeologyTemplate) * 2f;
	}
}
