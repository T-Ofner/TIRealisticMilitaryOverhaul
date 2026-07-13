using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200018A RID: 394
public class TIMissionCondition_TerrorizeVulnerableControlPoint : TIMissionCondition
{
	// Token: 0x060005E0 RID: 1504 RVA: 0x0001B352 File Offset: 0x00019552
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.ref_nation.controlPoints.Any<TIControlPoint>((TIControlPoint x) => x.CanBeTerrorized()))
		{
			return "_Pass";
		}
		return "TIMissionCondition_TerrorizeVulnerableControlPoint";
	}
}
