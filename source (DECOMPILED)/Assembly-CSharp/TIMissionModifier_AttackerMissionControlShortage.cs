using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000233 RID: 563
public class TIMissionModifier_AttackerMissionControlShortage : TIMissionModifier
{
	// Token: 0x06000769 RID: 1897 RVA: 0x000235D3 File Offset: 0x000217D3
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target.ref_hab != null || target.isSpaceShipState || target.isSpaceFleetState)
		{
			return -attackingCouncilor.ref_faction.GetAveragedMissionControlShortage();
		}
		return 0f;
	}
}
