using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000C3 RID: 195
public class TIGlobalCondition_bNuclearWeaponsUsed : TIGlobalCondition
{
	// Token: 0x0600038C RID: 908 RVA: 0x00012E93 File Offset: 0x00011093
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TIGlobalValuesState.GlobalValues.nuclearStrikes > 0, TIUtilities.GetBoolValue(this.strValue));
	}
}
