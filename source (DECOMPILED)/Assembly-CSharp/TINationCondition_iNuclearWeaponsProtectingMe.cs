using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000050 RID: 80
public class TINationCondition_iNuclearWeaponsProtectingMe : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x06000246 RID: 582 RVA: 0x00010645 File Offset: 0x0000E845
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.NumNuclearWeaponsDefendingMe(), TIUtilities.GetIntValue(this.strValue));
	}
}
