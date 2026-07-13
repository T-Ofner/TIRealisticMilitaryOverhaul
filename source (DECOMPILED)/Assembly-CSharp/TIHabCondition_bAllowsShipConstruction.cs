using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000101 RID: 257
public class TIHabCondition_bAllowsShipConstruction : TIHabCondition
{
	// Token: 0x06000428 RID: 1064 RVA: 0x0001464D File Offset: 0x0001284D
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.AllowsShipConstruction(null, false, false), TIUtilities.GetBoolValue(this.strValue));
	}
}
