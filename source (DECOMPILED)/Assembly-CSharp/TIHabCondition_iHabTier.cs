using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000EE RID: 238
public class TIHabCondition_iHabTier : TIHabCondition_Numeric
{
	// Token: 0x060003FE RID: 1022 RVA: 0x00014095 File Offset: 0x00012295
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.tier, TIUtilities.GetIntValue(this.strValue));
	}
}
