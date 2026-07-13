using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001A4 RID: 420
public class TIMissionCondition_FactionHasVulnerableProjects : TIMissionCondition
{
	// Token: 0x0600061A RID: 1562 RVA: 0x0001C325 File Offset: 0x0001A525
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.ref_faction.ProjectsVulnerableToSabotage(councilor.faction).Count > 0)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
