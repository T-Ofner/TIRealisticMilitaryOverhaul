using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000F0 RID: 240
public class TIHabCondition_iCrewSize : TIHabCondition_Numeric
{
	// Token: 0x06000402 RID: 1026 RVA: 0x00014110 File Offset: 0x00012310
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.crew, TIUtilities.GetIntValue(this.strValue));
	}
}
