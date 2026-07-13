using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000211 RID: 529
public class TIMissionModifier_IntelonDefendingCouncilor : TIMissionModifier
{
	// Token: 0x06000719 RID: 1817 RVA: 0x000226B8 File Offset: 0x000208B8
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TICouncilorState ref_councilor = target.ref_councilor;
		if (ref_councilor != null)
		{
			if (attackingCouncilor.faction.HasIntelOnCouncilorSecrets(ref_councilor))
			{
				return 5f;
			}
			if (attackingCouncilor.faction.HasIntelOnCouncilorMission(ref_councilor))
			{
				return 3f;
			}
			if (attackingCouncilor.faction.HasIntelOnCouncilorDetails(ref_councilor))
			{
				return 1f;
			}
		}
		return 0f;
	}
}
