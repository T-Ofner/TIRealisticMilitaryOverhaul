using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200020E RID: 526
public class TIMissionModifier_DefendedAsset : TIMissionModifier
{
	// Token: 0x06000713 RID: 1811 RVA: 0x00022510 File Offset: 0x00020710
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		if (target.isControlPointState && target.ref_controlPoint.defended)
		{
			num = TemplateManager.global.TIMissionModifier_DefendedAsset + TIEffectsState.SumEffectsModifiers(Context.DefendInterestsValue, attackingCouncilor.faction, TemplateManager.global.TIMissionModifier_DefendedAsset, null);
		}
		else if (target.isHabState && target.ref_hab.coreDefended)
		{
			num = TemplateManager.global.TIMissionModifier_DefendedAsset + TIEffectsState.SumEffectsModifiers(Context.DefendInterestsValue, attackingCouncilor.faction, TemplateManager.global.TIMissionModifier_DefendedAsset, null);
		}
		return num;
	}
}
