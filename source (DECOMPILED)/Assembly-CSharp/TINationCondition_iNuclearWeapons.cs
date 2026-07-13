using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200004F RID: 79
public class TINationCondition_iNuclearWeapons : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x06000244 RID: 580 RVA: 0x0001060A File Offset: 0x0000E80A
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.numNuclearWeapons, TIUtilities.GetIntValue(this.strValue));
	}
}
