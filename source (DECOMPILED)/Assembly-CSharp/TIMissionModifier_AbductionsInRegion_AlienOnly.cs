using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200022E RID: 558
public class TIMissionModifier_AbductionsInRegion_AlienOnly : TIMissionModifier_HideInCodex
{
	// Token: 0x0600075D RID: 1885 RVA: 0x000232C8 File Offset: 0x000214C8
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.CanDetectAbductions;
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x000232D0 File Offset: 0x000214D0
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIFactionState faction = attackingCouncilor.faction;
		TIRegionState ref_region = target.ref_region;
		if (faction.ideology.alien && ref_region != null)
		{
			return ref_region.GetAbductionsMissionBonusFromRegion();
		}
		return 0f;
	}
}
