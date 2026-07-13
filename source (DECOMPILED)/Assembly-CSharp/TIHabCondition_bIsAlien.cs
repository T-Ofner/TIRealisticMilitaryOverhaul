using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000ED RID: 237
public class TIHabCondition_bIsAlien : TIHabCondition
{
	// Token: 0x060003FC RID: 1020 RVA: 0x0001405A File Offset: 0x0001225A
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.IsAlien(), TIUtilities.GetBoolValue(this.strValue));
	}
}
