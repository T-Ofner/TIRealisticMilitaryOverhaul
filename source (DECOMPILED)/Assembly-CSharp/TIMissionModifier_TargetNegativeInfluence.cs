using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000246 RID: 582
public class TIMissionModifier_TargetNegativeInfluence : TIMissionModifier
{
	// Token: 0x0600078F RID: 1935 RVA: 0x00024208 File Offset: 0x00022408
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIFactionState ref_faction = target.ref_faction;
		if (ref_faction != null && ref_faction.GetCurrentResourceAmount(FactionResource.Influence) <= 0f)
		{
			TIFactionState ref_faction2 = target.ref_faction;
			if (ref_faction2 != null && ref_faction2.GetYearlyIncome(FactionResource.Influence, false, false, false) <= 0f)
			{
				return 6f;
			}
		}
		return 0f;
	}
}
