using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200004B RID: 75
public class TINationCondition_iWars : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x0600023C RID: 572 RVA: 0x000104D5 File Offset: 0x0000E6D5
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.wars.Count, TIUtilities.GetIntValue(this.strValue));
	}
}
