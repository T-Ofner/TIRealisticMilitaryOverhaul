using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000F5 RID: 245
public class TIHabCondition_bIsBase : TIHabCondition
{
	// Token: 0x06000410 RID: 1040 RVA: 0x000142BC File Offset: 0x000124BC
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.IsBase, TIUtilities.GetBoolValue(this.strValue));
	}
}
