using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000047 RID: 71
public class TINationCondition_iNavies : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x06000234 RID: 564 RVA: 0x000103BA File Offset: 0x0000E5BA
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.numNavies, TIUtilities.GetIntValue(this.strValue));
	}
}
