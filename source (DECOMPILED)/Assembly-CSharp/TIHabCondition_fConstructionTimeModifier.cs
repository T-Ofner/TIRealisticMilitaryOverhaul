using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200010A RID: 266
public class TIHabCondition_fConstructionTimeModifier : TIHabCondition_Numeric
{
	// Token: 0x0600043B RID: 1083 RVA: 0x00014988 File Offset: 0x00012B88
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.GetModuleConstructionTimeModifier(true, null), TIUtilities.GetFloatValue(this.strValue));
	}
}
