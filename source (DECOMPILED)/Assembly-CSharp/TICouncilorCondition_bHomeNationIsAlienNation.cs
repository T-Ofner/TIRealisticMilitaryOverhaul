using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000D8 RID: 216
public class TICouncilorCondition_bHomeNationIsAlienNation : TICouncilorCondition
{
	// Token: 0x060003BF RID: 959 RVA: 0x000137FC File Offset: 0x000119FC
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.homeNation.alienNation, TIUtilities.GetBoolValue(this.strValue));
	}
}
