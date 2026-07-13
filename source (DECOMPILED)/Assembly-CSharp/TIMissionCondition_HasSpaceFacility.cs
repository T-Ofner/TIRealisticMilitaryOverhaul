using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001AA RID: 426
public class TIMissionCondition_HasSpaceFacility : TIMissionCondition
{
	// Token: 0x06000626 RID: 1574 RVA: 0x0001C508 File Offset: 0x0001A708
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.isRegionState && possibleTarget.ref_region.hasAnySpaceFacility)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
