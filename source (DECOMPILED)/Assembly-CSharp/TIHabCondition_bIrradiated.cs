using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000103 RID: 259
public class TIHabCondition_bIrradiated : TIHabCondition
{
	// Token: 0x0600042C RID: 1068 RVA: 0x000146CE File Offset: 0x000128CE
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.irradiated, TIUtilities.GetBoolValue(this.strValue));
	}
}
