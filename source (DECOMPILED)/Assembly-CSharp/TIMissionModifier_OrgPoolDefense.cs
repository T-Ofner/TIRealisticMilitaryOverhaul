using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001FF RID: 511
public class TIMissionModifier_OrgPoolDefense : TIMissionModifier_JointCouncilStat
{
	// Token: 0x060006F2 RID: 1778 RVA: 0x00021BE5 File Offset: 0x0001FDE5
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target.ref_faction.unassignedOrgs.Contains(target.ref_org))
		{
			return base.GetModifier(attackingCouncilor, target, resourcesSpent, resource);
		}
		return 0f;
	}
}
