using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000128 RID: 296
public class TISpaceShipCondition_fLaserBonusPower_MJ : TISpaceShipCondition_Numeric
{
	// Token: 0x06000487 RID: 1159 RVA: 0x00015335 File Offset: 0x00013535
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_ship != null && TICondition.PassesComparison(this.sign, state.ref_ship.GetLaserBonusPower_MJ(), TIUtilities.GetFloatValue(this.strValue));
	}
}
