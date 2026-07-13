using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000BE RID: 190
public class TIGlobalCondition_fAtmosphericCO2_ppm : TIGlobalCondition
{
	// Token: 0x06000382 RID: 898 RVA: 0x00012DC1 File Offset: 0x00010FC1
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TIGlobalValuesState.GlobalValues.earthAtmosphericCO2_ppm, TIUtilities.GetFloatValue(this.strValue));
	}
}
