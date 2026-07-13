using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000FE RID: 254
public class TIHabCondition_fAssaultCombatValueCombined : TIHabCondition_Numeric
{
	// Token: 0x06000422 RID: 1058 RVA: 0x0001455C File Offset: 0x0001275C
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.AssaultCombatValue(true) + state.ref_hab.AssaultCombatValueFromDockedFleets(state.ref_faction, true), TIUtilities.GetFloatValue(this.strValue));
	}
}
