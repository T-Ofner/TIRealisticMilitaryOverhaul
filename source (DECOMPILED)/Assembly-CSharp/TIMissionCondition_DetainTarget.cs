using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200019A RID: 410
public class TIMissionCondition_DetainTarget : TIMissionCondition
{
	// Token: 0x06000603 RID: 1539 RVA: 0x0001BE98 File Offset: 0x0001A098
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.isCouncilorState)
		{
			return "TIMissionCondition_GenericFail";
		}
		TICouncilorState ref_councilor = possibleTarget.ref_councilor;
		if (ref_councilor.faction != councilor.faction && ref_councilor.faction != null && (ref_councilor.isHuman || councilor.faction.CanCaptureAlien) && councilor.faction.HasIntelOnCouncilorBasicData(ref_councilor))
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
