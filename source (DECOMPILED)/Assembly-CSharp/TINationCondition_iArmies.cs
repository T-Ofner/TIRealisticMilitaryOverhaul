using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000046 RID: 70
public class TINationCondition_iArmies : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x06000232 RID: 562 RVA: 0x0001037F File Offset: 0x0000E57F
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.numStandardArmies, TIUtilities.GetIntValue(this.strValue));
	}
}
