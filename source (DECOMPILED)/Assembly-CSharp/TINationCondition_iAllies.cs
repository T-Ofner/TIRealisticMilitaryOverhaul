using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000048 RID: 72
public class TINationCondition_iAllies : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x06000236 RID: 566 RVA: 0x000103F5 File Offset: 0x0000E5F5
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.allies.Count, TIUtilities.GetIntValue(this.strValue));
	}
}
