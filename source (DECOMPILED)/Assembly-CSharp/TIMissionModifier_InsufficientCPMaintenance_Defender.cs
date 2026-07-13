using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000251 RID: 593
public class TIMissionModifier_InsufficientCPMaintenance_Defender : TIMissionModifier
{
	// Token: 0x060007A9 RID: 1961 RVA: 0x000245A3 File Offset: 0x000227A3
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIFactionState ref_faction = target.ref_faction;
		if (ref_faction == null)
		{
			return 0f;
		}
		return ref_faction.GetAveragedControlPointCapPenaltyToMissions();
	}
}
