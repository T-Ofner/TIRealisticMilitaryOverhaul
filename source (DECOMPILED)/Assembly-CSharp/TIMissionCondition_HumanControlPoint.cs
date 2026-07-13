using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000187 RID: 391
public class TIMissionCondition_HumanControlPoint : TIMissionCondition
{
	// Token: 0x060005DA RID: 1498 RVA: 0x0001B2D6 File Offset: 0x000194D6
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.ref_controlPoint.faction.IsAlienFaction)
		{
			return "_Pass";
		}
		return "TIMissionCondition_HumanControlPoint";
	}
}
