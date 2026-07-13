using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200004D RID: 77
public class TINationCondition_iClaims : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x06000240 RID: 576 RVA: 0x00010555 File Offset: 0x0000E755
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.claims.Count, TIUtilities.GetIntValue(this.strValue));
	}
}
