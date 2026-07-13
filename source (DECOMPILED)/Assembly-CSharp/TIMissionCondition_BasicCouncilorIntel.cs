using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001A0 RID: 416
public class TIMissionCondition_BasicCouncilorIntel : TIMissionCondition
{
	// Token: 0x06000611 RID: 1553 RVA: 0x0001C1E4 File Offset: 0x0001A3E4
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.isCouncilorState)
		{
			return "TIMissionCondition_GenericFail";
		}
		TICouncilorState ref_councilor = possibleTarget.ref_councilor;
		if (((ref_councilor != null) ? ref_councilor.faction : null) != null && councilor.faction.HasIntelOnCouncilorBasicData(ref_councilor))
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
