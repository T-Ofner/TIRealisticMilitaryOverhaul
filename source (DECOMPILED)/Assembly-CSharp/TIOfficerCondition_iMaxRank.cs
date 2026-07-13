using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200012F RID: 303
public class TIOfficerCondition_iMaxRank : TIOfficerCondition_Numeric
{
	// Token: 0x06000497 RID: 1175 RVA: 0x000154DF File Offset: 0x000136DF
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_officer != null && TICondition.PassesComparison(this.sign, state.ref_officer.maxRank, TIUtilities.GetIntValue(this.strValue));
	}
}
