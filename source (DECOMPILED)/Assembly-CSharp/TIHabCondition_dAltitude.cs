using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000104 RID: 260
public class TIHabCondition_dAltitude : TIHabCondition_Numeric
{
	// Token: 0x0600042E RID: 1070 RVA: 0x00014709 File Offset: 0x00012909
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.altitude, TIUtilities.GetDoubleValue(this.strValue));
	}
}
