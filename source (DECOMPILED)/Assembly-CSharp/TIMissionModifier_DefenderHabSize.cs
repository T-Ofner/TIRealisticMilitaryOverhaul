using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000235 RID: 565
public class TIMissionModifier_DefenderHabSize : TIMissionModifier
{
	// Token: 0x0600076D RID: 1901 RVA: 0x00023648 File Offset: 0x00021848
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIHabState ref_hab = target.ref_hab;
		int? num = ((ref_hab != null) ? new int?(ref_hab.numCompletedModules) : null);
		if (num == null)
		{
			return 0f;
		}
		return (float)num.GetValueOrDefault();
	}
}
