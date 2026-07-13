using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000C1 RID: 193
public class TIGlobalCondition_fStratosphericAerosols_ppm : TIGlobalCondition
{
	// Token: 0x06000388 RID: 904 RVA: 0x00012E3F File Offset: 0x0001103F
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TIGlobalValuesState.GlobalValues.stratosphericAerosols_ppm, TIUtilities.GetFloatValue(this.strValue));
	}
}
