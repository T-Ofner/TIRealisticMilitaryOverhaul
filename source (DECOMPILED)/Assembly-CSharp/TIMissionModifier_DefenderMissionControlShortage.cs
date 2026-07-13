using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000234 RID: 564
public class TIMissionModifier_DefenderMissionControlShortage : TIMissionModifier
{
	// Token: 0x0600076B RID: 1899 RVA: 0x0002360D File Offset: 0x0002180D
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target.ref_hab != null || target.isSpaceShipState || target.isSpaceFleetState)
		{
			return -target.ref_faction.GetAveragedMissionControlShortage();
		}
		return 0f;
	}
}
