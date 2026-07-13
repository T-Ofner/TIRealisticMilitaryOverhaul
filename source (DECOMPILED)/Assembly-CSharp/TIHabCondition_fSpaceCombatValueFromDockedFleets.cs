using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000FA RID: 250
public class TIHabCondition_fSpaceCombatValueFromDockedFleets : TIHabCondition_Numeric
{
	// Token: 0x0600041A RID: 1050 RVA: 0x00014468 File Offset: 0x00012668
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.SpaceCombatValueFromDockedFleets(), TIUtilities.GetFloatValue(this.strValue));
	}
}
