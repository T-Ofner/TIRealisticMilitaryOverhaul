using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000C5 RID: 197
public class TIGlobalCondition_bLooseNukes : TIGlobalCondition
{
	// Token: 0x06000390 RID: 912 RVA: 0x00012EEA File Offset: 0x000110EA
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TIGlobalValuesState.GlobalValues.looseNukes > 0, TIUtilities.GetBoolValue(this.strValue));
	}
}
