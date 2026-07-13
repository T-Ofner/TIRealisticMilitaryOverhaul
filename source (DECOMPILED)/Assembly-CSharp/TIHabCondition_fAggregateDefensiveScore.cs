using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000FB RID: 251
public class TIHabCondition_fAggregateDefensiveScore : TIHabCondition_Numeric
{
	// Token: 0x0600041C RID: 1052 RVA: 0x000144A3 File Offset: 0x000126A3
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.AggregateDefensiveScore_Station(), TIUtilities.GetFloatValue(this.strValue));
	}
}
