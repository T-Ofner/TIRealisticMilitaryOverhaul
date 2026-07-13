using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200024C RID: 588
public class TIMissionModifier_MyFactionLoyaltyMonitor : TIMissionModifier_HideInCodex
{
	// Token: 0x0600079D RID: 1949 RVA: 0x0002441A File Offset: 0x0002261A
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.finishedProjectNames.Contains("Project_CyberneticImplants");
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x0002442C File Offset: 0x0002262C
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target.isCouncilorState && attackingCouncilor.faction == target.ref_faction && target.ref_councilor.traitTemplateNames.Contains("LoyaltyMonitor"))
		{
			return -50f;
		}
		return 0f;
	}
}
