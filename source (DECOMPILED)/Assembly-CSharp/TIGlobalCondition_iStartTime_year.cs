using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000C7 RID: 199
public class TIGlobalCondition_iStartTime_year : TIGlobalCondition
{
	// Token: 0x06000394 RID: 916 RVA: 0x00012F3D File Offset: 0x0001113D
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, GameStateManager.Time().template.year, TIUtilities.GetIntValue(this.strValue));
	}
}
