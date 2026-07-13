using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000BC RID: 188
public class TIGlobalCondition_fTemperatureAnomaly_C : TIGlobalCondition
{
	// Token: 0x0600037E RID: 894 RVA: 0x00012D68 File Offset: 0x00010F68
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TIGlobalValuesState.GlobalValues.temperatureAnomaly_C, TIUtilities.GetFloatValue(this.strValue));
	}
}
