using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000E1 RID: 225
public class TICouncilorCondition_bInAHab : TICouncilorCondition
{
	// Token: 0x060003DB RID: 987 RVA: 0x00013C0B File Offset: 0x00011E0B
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.ref_hab != null, TIUtilities.GetBoolValue(this.strValue));
	}
}
