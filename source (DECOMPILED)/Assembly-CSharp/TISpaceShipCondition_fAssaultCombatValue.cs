using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000122 RID: 290
public class TISpaceShipCondition_fAssaultCombatValue : TISpaceShipCondition_Numeric
{
	// Token: 0x06000474 RID: 1140 RVA: 0x0001509F File Offset: 0x0001329F
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_ship != null && TICondition.PassesComparison(this.sign, state.ref_ship.AssaultCombatValue(true), TIUtilities.GetFloatValue(this.strValue));
	}
}
