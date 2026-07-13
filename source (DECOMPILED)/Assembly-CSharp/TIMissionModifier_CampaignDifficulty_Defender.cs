using System;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001F4 RID: 500
public class TIMissionModifier_CampaignDifficulty_Defender : TIMissionModifier
{
	// Token: 0x060006D5 RID: 1749 RVA: 0x0002196B File Offset: 0x0001FB6B
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		return TemplateManager.global.AI_GlobalMissionDifficultyModifier_Def(attackingCouncilor, target);
	}

	// Token: 0x170000EE RID: 238
	// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0002197C File Offset: 0x0001FB7C
	public override string displayName
	{
		get
		{
			return new StringBuilder(Loc.T("UI.Options.DifficultyLabel")).Append(" ").Append(Loc.T(new StringBuilder("UI.Options.Difficulty").Append(GameStateManager.GlobalValues().difficulty).ToString())).ToString();
		}
	}
}
