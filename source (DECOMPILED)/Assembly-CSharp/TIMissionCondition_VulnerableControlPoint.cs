using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000185 RID: 389
public class TIMissionCondition_VulnerableControlPoint : TIMissionCondition
{
	// Token: 0x060005D6 RID: 1494 RVA: 0x0001B280 File Offset: 0x00019480
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.ref_controlPoint.CanBeAttacked(councilor.faction))
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
