using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000E0 RID: 224
public class TICouncilorCondition_bOnAShip : TICouncilorCondition
{
	// Token: 0x060003D9 RID: 985 RVA: 0x00013BCA File Offset: 0x00011DCA
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.ref_fleet != null, TIUtilities.GetBoolValue(this.strValue));
	}
}
