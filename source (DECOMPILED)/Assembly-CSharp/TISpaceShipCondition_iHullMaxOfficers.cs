using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200012A RID: 298
public class TISpaceShipCondition_iHullMaxOfficers : TISpaceShipCondition_Numeric
{
	// Token: 0x0600048C RID: 1164 RVA: 0x000153F0 File Offset: 0x000135F0
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_ship != null && TICondition.PassesComparison(this.sign, state.ref_ship.hull.maxOfficers, TIUtilities.GetIntValue(this.strValue));
	}
}
