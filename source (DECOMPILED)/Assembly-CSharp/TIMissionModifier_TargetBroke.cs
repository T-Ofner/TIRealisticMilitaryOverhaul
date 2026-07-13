using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000247 RID: 583
public class TIMissionModifier_TargetBroke : TIMissionModifier
{
	// Token: 0x06000791 RID: 1937 RVA: 0x0002426C File Offset: 0x0002246C
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIFactionState ref_faction = target.ref_faction;
		if (ref_faction != null && ref_faction.GetCurrentResourceAmount(FactionResource.Money) <= 0f)
		{
			TIFactionState ref_faction2 = target.ref_faction;
			if (ref_faction2 != null && ref_faction2.GetYearlyIncome(FactionResource.Money, false, false, false) <= 0f)
			{
				return 6f;
			}
		}
		return 0f;
	}
}
