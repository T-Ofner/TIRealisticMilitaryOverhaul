using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000257 RID: 599
public class TIMissionModifier_OrgDefenses_Admin : TIMissionModifier
{
	// Token: 0x060007B7 RID: 1975 RVA: 0x0002478C File Offset: 0x0002298C
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target.isOrgState)
		{
			return (float)target.ref_org.administration * 2f;
		}
		return 0f;
	}
}
