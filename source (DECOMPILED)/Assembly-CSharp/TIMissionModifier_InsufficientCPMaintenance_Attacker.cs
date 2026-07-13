using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000250 RID: 592
public class TIMissionModifier_InsufficientCPMaintenance_Attacker : TIMissionModifier
{
	// Token: 0x060007A7 RID: 1959 RVA: 0x0002458E File Offset: 0x0002278E
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		return attackingCouncilor.faction.GetAveragedControlPointCapPenaltyToMissions();
	}
}
