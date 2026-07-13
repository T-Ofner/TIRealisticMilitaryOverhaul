using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000256 RID: 598
public class TIMissionModifier_OrgDefenses : TIMissionModifier
{
	// Token: 0x060007B5 RID: 1973 RVA: 0x00024750 File Offset: 0x00022950
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		if (target.isOrgState)
		{
			return (float)target.ref_org.tier * TemplateManager.global.TIMissionModifier_OrgDefenses;
		}
		return num;
	}
}
