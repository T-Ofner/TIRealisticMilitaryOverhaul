using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001B5 RID: 437
public class TIMissionCondition_MinimumUnrest : TIMissionCondition
{
	// Token: 0x0600063E RID: 1598 RVA: 0x0001C978 File Offset: 0x0001AB78
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		TINationState ref_nation = possibleTarget.ref_nation;
		if (ref_nation != null && ref_nation.unrest > 0f)
		{
			return "_Pass";
		}
		return "TIMissionCondition_MinimumUnrest";
	}
}
