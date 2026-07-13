using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200024D RID: 589
public class TIMissionModifier_AlienDetainDifficulty : TIMissionModifier_HideInCodex
{
	// Token: 0x060007A0 RID: 1952 RVA: 0x00024473 File Offset: 0x00022673
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.finishedProjectNames.Contains("Project_AlienContainment");
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x00024485 File Offset: 0x00022685
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target.isCouncilorState && target.ref_councilor.isAlien)
		{
			return 6f;
		}
		return 0f;
	}
}
