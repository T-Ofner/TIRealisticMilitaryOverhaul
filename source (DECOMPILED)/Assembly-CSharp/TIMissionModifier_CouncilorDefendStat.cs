using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001FC RID: 508
public class TIMissionModifier_CouncilorDefendStat : TIMissionModifier_CouncilorStat
{
	// Token: 0x060006EA RID: 1770 RVA: 0x00021B34 File Offset: 0x0001FD34
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		TICouncilorState ref_councilor = target.ref_councilor;
		if (ref_councilor != null)
		{
			num = (float)ref_councilor.GetAttribute(this.defenderAttribute, true, true, true, false, false, false) * this.multiplier;
		}
		return num;
	}

	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x060006EB RID: 1771 RVA: 0x00021B73 File Offset: 0x0001FD73
	public override string displayName
	{
		get
		{
			return TIUtilities.GetAttributeString(this.defenderAttribute);
		}
	}
}
