using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200011E RID: 286
public class TIFleetCondition_fAssaultCombatValue : TIFleetCondition_Numeric
{
	// Token: 0x0600046B RID: 1131 RVA: 0x00014FD7 File Offset: 0x000131D7
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_fleet != null && TICondition.PassesComparison(this.sign, state.ref_fleet.AssaultCombatValue(true), TIUtilities.GetFloatValue(this.strValue));
	}
}
