using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000D1 RID: 209
public class TICouncilorCondition_bInFactionOwnedNation : TICouncilorCondition
{
	// Token: 0x060003AA RID: 938 RVA: 0x00013304 File Offset: 0x00011504
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060003AB RID: 939 RVA: 0x0001330C File Offset: 0x0001150C
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && state.ref_councilor.currentNation != null && TICondition.PassesComparison(this.sign, state.ref_councilor.currentNation.ref_faction == state.ref_councilor.ref_faction, TIUtilities.GetBoolValue(this.strValue));
	}
}
