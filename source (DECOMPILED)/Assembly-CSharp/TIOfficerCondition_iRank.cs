using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200012E RID: 302
public class TIOfficerCondition_iRank : TIOfficerCondition_Numeric
{
	// Token: 0x06000495 RID: 1173 RVA: 0x000154A4 File Offset: 0x000136A4
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_officer != null && TICondition.PassesComparison(this.sign, state.ref_officer.rank, TIUtilities.GetIntValue(this.strValue));
	}
}
