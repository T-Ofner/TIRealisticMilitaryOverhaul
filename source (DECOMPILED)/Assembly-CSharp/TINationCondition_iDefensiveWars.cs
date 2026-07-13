using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000062 RID: 98
public class TINationCondition_iDefensiveWars : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x06000277 RID: 631 RVA: 0x00010D0B File Offset: 0x0000EF0B
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.defensiveWarsImLeading.Count<TIWarState>(), TIUtilities.GetIntValue(this.strValue));
	}
}
