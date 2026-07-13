using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000049 RID: 73
public class TINationCondition_iFederationMembers : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x06000238 RID: 568 RVA: 0x00010438 File Offset: 0x0000E638
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && state.ref_nation.inFederation && TICondition.PassesComparison(this.sign, state.ref_nation.federation.members.Count, TIUtilities.GetIntValue(this.strValue));
	}
}
