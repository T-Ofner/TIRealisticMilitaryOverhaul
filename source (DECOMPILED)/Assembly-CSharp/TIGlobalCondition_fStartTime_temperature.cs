using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000CA RID: 202
public class TIGlobalCondition_fStartTime_temperature : TIGlobalCondition
{
	// Token: 0x0600039A RID: 922 RVA: 0x00013010 File Offset: 0x00011210
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TIGlobalValuesState.GlobalValues.temperatureAnomaly_C_startTime, TIUtilities.GetFloatValue(this.strValue));
	}
}
