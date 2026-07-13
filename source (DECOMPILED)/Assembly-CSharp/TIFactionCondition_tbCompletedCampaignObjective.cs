using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200009D RID: 157
public class TIFactionCondition_tbCompletedCampaignObjective : TIFactionCondition
{
	// Token: 0x06000321 RID: 801 RVA: 0x000120A8 File Offset: 0x000102A8
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison<TIObjectiveTemplate>(this.sign, TIUtilities.GetTemplateValue<TIObjectiveTemplate>(this.strValue), state.ref_faction.GetObjectivesByTypeAndStatus(ObjectiveType.Campaign, ObjectiveStatus.Completed));
	}
}
