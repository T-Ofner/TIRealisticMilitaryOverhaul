using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000061 RID: 97
public class TINationCondition_iOffensiveWars : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x06000275 RID: 629 RVA: 0x00010CCB File Offset: 0x0000EECB
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.offensiveWarsImLeading.Count<TIWarState>(), TIUtilities.GetIntValue(this.strValue));
	}
}
