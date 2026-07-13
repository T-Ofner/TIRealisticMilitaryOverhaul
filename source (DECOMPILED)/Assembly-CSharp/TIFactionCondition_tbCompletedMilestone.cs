using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200009F RID: 159
public class TIFactionCondition_tbCompletedMilestone : TIFactionCondition
{
	// Token: 0x06000325 RID: 805 RVA: 0x00012122 File Offset: 0x00010322
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison<CampaignMilestone>(this.sign, this.strValue.ToEnum(CampaignMilestone.None), state.ref_faction.milestones);
	}
}
