using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000C4 RID: 196
public class TIGlobalCondition_iLooseNukes : TIGlobalCondition
{
	// Token: 0x0600038E RID: 910 RVA: 0x00012EC0 File Offset: 0x000110C0
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TIGlobalValuesState.GlobalValues.looseNukes, TIUtilities.GetIntValue(this.strValue));
	}
}
