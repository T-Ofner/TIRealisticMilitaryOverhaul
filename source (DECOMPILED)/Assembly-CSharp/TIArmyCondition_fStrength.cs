using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200013D RID: 317
public class TIArmyCondition_fStrength : TIArmyCondition_Numeric
{
	// Token: 0x060004BE RID: 1214 RVA: 0x00015860 File Offset: 0x00013A60
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_army.strength, TIUtilities.GetFloatValue(this.strValue));
	}
}
