using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000F4 RID: 244
public class TIHabCondition_bIsStation : TIHabCondition
{
	// Token: 0x0600040E RID: 1038 RVA: 0x00014281 File Offset: 0x00012481
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.IsStation, TIUtilities.GetBoolValue(this.strValue));
	}
}
