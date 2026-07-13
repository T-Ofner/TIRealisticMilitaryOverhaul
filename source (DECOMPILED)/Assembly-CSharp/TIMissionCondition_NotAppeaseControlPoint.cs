using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001AC RID: 428
public class TIMissionCondition_NotAppeaseControlPoint : TIMissionCondition
{
	// Token: 0x0600062A RID: 1578 RVA: 0x0001C565 File Offset: 0x0001A765
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.ref_controlPoint.faction.isAlienAppeaser)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
