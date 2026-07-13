using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001B7 RID: 439
public class TIMissionCondition_FreeCouncilor : TIMissionCondition
{
	// Token: 0x06000643 RID: 1603 RVA: 0x0001CA94 File Offset: 0x0001AC94
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.isCouncilorState && !possibleTarget.ref_councilor.active && possibleTarget.ref_councilor.detained)
		{
			return "TIMissionCondition_FreeCouncilor";
		}
		return "_Pass";
	}
}
