using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000DF RID: 223
public class TICouncilorCondition_bInSpace : TICouncilorCondition
{
	// Token: 0x060003D7 RID: 983 RVA: 0x00013B68 File Offset: 0x00011D68
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.ref_hab != null || state.ref_councilor.ref_fleet != null, TIUtilities.GetBoolValue(this.strValue));
	}
}
