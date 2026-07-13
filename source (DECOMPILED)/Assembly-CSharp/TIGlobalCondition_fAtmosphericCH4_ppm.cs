using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000BF RID: 191
public class TIGlobalCondition_fAtmosphericCH4_ppm : TIGlobalCondition
{
	// Token: 0x06000384 RID: 900 RVA: 0x00012DEB File Offset: 0x00010FEB
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TIGlobalValuesState.GlobalValues.earthAtmosphericCH4_ppm, TIUtilities.GetFloatValue(this.strValue));
	}
}
