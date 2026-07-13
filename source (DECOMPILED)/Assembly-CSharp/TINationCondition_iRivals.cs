using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200004A RID: 74
public class TINationCondition_iRivals : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x0600023A RID: 570 RVA: 0x00010495 File Offset: 0x0000E695
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.rivals.Count, TIUtilities.GetIntValue(this.strValue));
	}
}
