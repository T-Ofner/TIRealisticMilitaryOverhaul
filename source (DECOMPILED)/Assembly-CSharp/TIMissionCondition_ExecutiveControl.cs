using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001AE RID: 430
public class TIMissionCondition_ExecutiveControl : TIMissionCondition
{
	// Token: 0x0600062E RID: 1582 RVA: 0x0001C5C0 File Offset: 0x0001A7C0
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		TINationState ref_nation = possibleTarget.ref_nation;
		if (councilor.faction == ref_nation.executiveFaction && !ref_nation.executiveControlPoint.benefitsDisabled)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
