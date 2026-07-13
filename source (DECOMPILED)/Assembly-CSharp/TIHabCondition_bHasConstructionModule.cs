using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200010B RID: 267
public class TIHabCondition_bHasConstructionModule : TIHabCondition
{
	// Token: 0x0600043D RID: 1085 RVA: 0x000149C5 File Offset: 0x00012BC5
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.GetModuleConstructionTimeModifier(true, null) < 1f, TIUtilities.GetBoolValue(this.strValue));
	}
}
