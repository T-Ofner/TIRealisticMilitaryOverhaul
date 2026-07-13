using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200005F RID: 95
public class TINationCondition_fCorruption : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x06000270 RID: 624 RVA: 0x00010C25 File Offset: 0x0000EE25
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.corruption, TIUtilities.GetFloatValue(this.strValue));
	}
}
