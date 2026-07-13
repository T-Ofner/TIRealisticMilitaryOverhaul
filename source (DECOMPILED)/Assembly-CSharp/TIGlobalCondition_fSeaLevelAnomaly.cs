using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000C9 RID: 201
public class TIGlobalCondition_fSeaLevelAnomaly : TIGlobalCondition
{
	// Token: 0x06000398 RID: 920 RVA: 0x00012FE5 File Offset: 0x000111E5
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TIGlobalValuesState.GlobalValues.globalSeaLevelAnomaly_cm, TIUtilities.GetFloatValue(this.strValue));
	}
}
