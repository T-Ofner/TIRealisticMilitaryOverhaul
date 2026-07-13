using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000EF RID: 239
public class TIHabCondition_iHabSectors : TIHabCondition_Numeric
{
	// Token: 0x06000400 RID: 1024 RVA: 0x000140D0 File Offset: 0x000122D0
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.sectors.Count, TIUtilities.GetIntValue(this.strValue));
	}
}
