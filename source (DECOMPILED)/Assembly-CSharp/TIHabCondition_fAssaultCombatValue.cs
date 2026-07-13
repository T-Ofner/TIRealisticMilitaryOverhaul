using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000FC RID: 252
public class TIHabCondition_fAssaultCombatValue : TIHabCondition_Numeric
{
	// Token: 0x0600041E RID: 1054 RVA: 0x000144DE File Offset: 0x000126DE
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.AssaultCombatValue(true), TIUtilities.GetFloatValue(this.strValue));
	}
}
