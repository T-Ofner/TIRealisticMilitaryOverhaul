using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001AD RID: 429
public class TIMissionCondition_NotAlienControlPoint : TIMissionCondition
{
	// Token: 0x0600062C RID: 1580 RVA: 0x0001C592 File Offset: 0x0001A792
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.ref_controlPoint.faction.IsAlienFaction)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
