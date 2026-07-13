using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000E2 RID: 226
public class TICouncilorCondition_bDetained : TICouncilorCondition
{
	// Token: 0x060003DD RID: 989 RVA: 0x00013C4C File Offset: 0x00011E4C
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.detained, TIUtilities.GetBoolValue(this.strValue));
	}
}
