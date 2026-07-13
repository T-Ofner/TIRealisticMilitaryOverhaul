using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000100 RID: 256
public class TIHabCondition_fMarineCombatValueCombined : TIHabCondition_Numeric
{
	// Token: 0x06000426 RID: 1062 RVA: 0x000145F4 File Offset: 0x000127F4
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.MarineModuleCombatValue() + state.ref_hab.AssaultCombatValueFromDockedFleets(state.ref_faction, true), TIUtilities.GetFloatValue(this.strValue));
	}
}
