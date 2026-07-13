using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001FE RID: 510
public class TIMissionModifier_OrgDefense : TIMissionModifier
{
	// Token: 0x060006F0 RID: 1776 RVA: 0x00021BB8 File Offset: 0x0001FDB8
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		TIOrgState tiorgState = target as TIOrgState;
		if (tiorgState != null)
		{
			num = tiorgState.takeoverDefense;
		}
		return num;
	}
}
