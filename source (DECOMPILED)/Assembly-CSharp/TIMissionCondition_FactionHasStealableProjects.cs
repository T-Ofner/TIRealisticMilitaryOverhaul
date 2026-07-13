using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001A3 RID: 419
public class TIMissionCondition_FactionHasStealableProjects : TIMissionCondition
{
	// Token: 0x06000618 RID: 1560 RVA: 0x0001C2F1 File Offset: 0x0001A4F1
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.ref_faction.StealableProjects(councilor.faction).Count > 0)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
