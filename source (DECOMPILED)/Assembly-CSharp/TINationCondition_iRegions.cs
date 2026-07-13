using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200004C RID: 76
public class TINationCondition_iRegions : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x0600023E RID: 574 RVA: 0x00010515 File Offset: 0x0000E715
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.regions.Count, TIUtilities.GetIntValue(this.strValue));
	}
}
