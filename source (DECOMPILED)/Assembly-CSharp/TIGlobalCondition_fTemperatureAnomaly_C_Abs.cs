using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020000BD RID: 189
public class TIGlobalCondition_fTemperatureAnomaly_C_Abs : TIGlobalCondition
{
	// Token: 0x06000380 RID: 896 RVA: 0x00012D92 File Offset: 0x00010F92
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, Mathf.Abs(TIGlobalValuesState.GlobalValues.temperatureAnomaly_C), TIUtilities.GetFloatValue(this.strValue));
	}
}
