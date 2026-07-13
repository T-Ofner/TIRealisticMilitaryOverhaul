using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000253 RID: 595
public class TIMissionModifier_NationSizeEnthrallDifficulty : TIMissionModifier
{
	// Token: 0x060007AE RID: 1966 RVA: 0x0002462A File Offset: 0x0002282A
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		return (float)target.ref_nation.numControlPoints_unclamped * TemplateManager.global.enthrallElitesBySizeMultiplier;
	}
}
