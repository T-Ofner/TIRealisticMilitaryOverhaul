using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000200 RID: 512
public class TIMissionModifier_TargetNationGDP : TIMissionModifier
{
	// Token: 0x060006F4 RID: 1780 RVA: 0x00021C18 File Offset: 0x0001FE18
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target == null)
		{
			return 0f;
		}
		float num = 0f;
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState != null)
		{
			num = tinationState.missionDifficultyEconomyScore * TemplateManager.global.TIMissionModifier_TargetNationGDP_Multiplier;
		}
		return num;
	}
}
