using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000CD RID: 205
public class TIGlobalCondition_bAllFactionsCompletedMilestone : TIGlobalCondition
{
	// Token: 0x060003A0 RID: 928 RVA: 0x00013148 File Offset: 0x00011348
	public override bool PassesCondition(TIGameState state)
	{
		CampaignMilestone campaignMilestone = this.strIdx.ToEnum(CampaignMilestone.None);
		int num = 0;
		TIFactionState[] array = GameStateManager.AllHumanFactions();
		int num2 = 0;
		while (num2 < array.Length && array[num2].milestones.Contains(campaignMilestone))
		{
			num++;
			num2++;
		}
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, num == GameStateManager.AllHumanFactions().Count<TIFactionState>(), TIUtilities.GetBoolValue(this.strValue));
	}
}
