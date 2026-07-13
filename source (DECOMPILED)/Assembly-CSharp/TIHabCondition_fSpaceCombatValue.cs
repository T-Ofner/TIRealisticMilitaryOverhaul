using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000F9 RID: 249
public class TIHabCondition_fSpaceCombatValue : TIHabCondition_Numeric
{
	// Token: 0x06000418 RID: 1048 RVA: 0x0001442D File Offset: 0x0001262D
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.SpaceCombatValue(), TIUtilities.GetFloatValue(this.strValue));
	}
}
