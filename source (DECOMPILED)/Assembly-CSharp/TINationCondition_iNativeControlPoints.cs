using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000055 RID: 85
public class TINationCondition_iNativeControlPoints : TINationCondition
{
	// Token: 0x06000252 RID: 594 RVA: 0x0001082F File Offset: 0x0000EA2F
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.NumNativeControlPoints, TIUtilities.GetIntValue(this.strValue));
	}
}
