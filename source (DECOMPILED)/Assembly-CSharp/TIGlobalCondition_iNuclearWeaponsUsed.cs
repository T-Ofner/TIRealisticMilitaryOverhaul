using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000C2 RID: 194
public class TIGlobalCondition_iNuclearWeaponsUsed : TIGlobalCondition
{
	// Token: 0x0600038A RID: 906 RVA: 0x00012E69 File Offset: 0x00011069
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TIGlobalValuesState.GlobalValues.nuclearStrikes, TIUtilities.GetIntValue(this.strValue));
	}
}
