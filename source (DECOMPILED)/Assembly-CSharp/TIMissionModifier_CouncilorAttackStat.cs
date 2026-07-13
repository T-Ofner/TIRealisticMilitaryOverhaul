using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001F9 RID: 505
public class TIMissionModifier_CouncilorAttackStat : TIMissionModifier_CouncilorStat
{
	// Token: 0x060006E1 RID: 1761 RVA: 0x00021A53 File Offset: 0x0001FC53
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		return (float)attackingCouncilor.GetAttribute(this.attackerAttribute, true, true, true, false, false, false) * this.multiplier;
	}

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x060006E2 RID: 1762 RVA: 0x00021A6F File Offset: 0x0001FC6F
	public override string displayName
	{
		get
		{
			return TIUtilities.GetAttributeString(this.attackerAttribute);
		}
	}
}
