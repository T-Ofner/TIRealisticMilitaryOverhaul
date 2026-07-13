using System;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001F3 RID: 499
public class TIMissionModifier_CampaignDifficulty_Attacker : TIMissionModifier
{
	// Token: 0x060006D2 RID: 1746 RVA: 0x00021901 File Offset: 0x0001FB01
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		return TemplateManager.global.AI_GlobalMissionDifficultyModifier_Att(attackingCouncilor, target);
	}

	// Token: 0x170000ED RID: 237
	// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00021910 File Offset: 0x0001FB10
	public override string displayName
	{
		get
		{
			return new StringBuilder(Loc.T("UI.Options.DifficultyLabel")).Append(" ").Append(Loc.T(new StringBuilder("UI.Options.Difficulty").Append(GameStateManager.GlobalValues().difficulty).ToString())).ToString();
		}
	}
}
