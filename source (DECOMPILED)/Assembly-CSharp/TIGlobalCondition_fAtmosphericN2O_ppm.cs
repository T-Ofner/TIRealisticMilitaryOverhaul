using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000C0 RID: 192
public class TIGlobalCondition_fAtmosphericN2O_ppm : TIGlobalCondition
{
	// Token: 0x06000386 RID: 902 RVA: 0x00012E15 File Offset: 0x00011015
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TIGlobalValuesState.GlobalValues.earthAtmosphericN2O_ppm, TIUtilities.GetFloatValue(this.strValue));
	}
}
