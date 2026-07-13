using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200005A RID: 90
public class TINationCondition_iExecFactionUndefendedCPs : TINationCondition
{
	// Token: 0x06000260 RID: 608 RVA: 0x000109EC File Offset: 0x0000EBEC
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.CountFactionControlPoints(state.ref_nation.executiveFaction, true, false, false), TIUtilities.GetIntValue(this.strValue));
	}
}
