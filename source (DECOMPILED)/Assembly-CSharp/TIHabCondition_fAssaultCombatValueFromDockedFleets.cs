using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000FD RID: 253
public class TIHabCondition_fAssaultCombatValueFromDockedFleets : TIHabCondition_Numeric
{
	// Token: 0x06000420 RID: 1056 RVA: 0x0001451A File Offset: 0x0001271A
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.AssaultCombatValueFromDockedFleets(state.ref_faction, true), TIUtilities.GetFloatValue(this.strValue));
	}
}
