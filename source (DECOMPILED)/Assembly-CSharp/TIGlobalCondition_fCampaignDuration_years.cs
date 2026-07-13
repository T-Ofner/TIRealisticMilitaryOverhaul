using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000C6 RID: 198
public class TIGlobalCondition_fCampaignDuration_years : TIGlobalCondition
{
	// Token: 0x06000392 RID: 914 RVA: 0x00012F17 File Offset: 0x00011117
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, TITimeState.CampaignDuration_years_Exact(), TIUtilities.GetFloatValue(this.strValue));
	}
}
