using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001F6 RID: 502
public class TIMissionModifier_ContextBased_Attacker : TIMissionModifier_ContextBased
{
	// Token: 0x060006DA RID: 1754 RVA: 0x000219E7 File Offset: 0x0001FBE7
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		return TIEffectsState.SumEffectsModifiers(this.context, attackingCouncilor.faction, 0f, null);
	}
}
