using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000044 RID: 68
public class TINationCondition_iControlPoints : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x0600022E RID: 558 RVA: 0x000102E6 File Offset: 0x0000E4E6
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.numControlPoints, TIUtilities.GetIntValue(this.strValue));
	}
}
