using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200009E RID: 158
public class TIFactionCondition_tbUnlockedCampaignObjective : TIFactionCondition
{
	// Token: 0x06000323 RID: 803 RVA: 0x000120E5 File Offset: 0x000102E5
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison<TIObjectiveTemplate>(this.sign, TIUtilities.GetTemplateValue<TIObjectiveTemplate>(this.strValue), state.ref_faction.GetObjectivesByTypeAndStatus(ObjectiveType.Campaign, ObjectiveStatus.Unlocked));
	}
}
