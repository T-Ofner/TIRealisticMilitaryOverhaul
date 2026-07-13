using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000212 RID: 530
public class TIMissionModifier_DetainedCouncilor : TIMissionModifier
{
	// Token: 0x0600071B RID: 1819 RVA: 0x00022720 File Offset: 0x00020920
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TICouncilorState ref_councilor = target.ref_councilor;
		if (ref_councilor != null)
		{
			if (ref_councilor.detainingFaction == attackingCouncilor.faction)
			{
				return 8f;
			}
			if (ref_councilor.detained)
			{
				return 4f;
			}
		}
		return 0f;
	}
}
