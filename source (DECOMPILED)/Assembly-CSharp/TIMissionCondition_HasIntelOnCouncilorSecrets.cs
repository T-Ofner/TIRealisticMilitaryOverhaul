using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001A2 RID: 418
public class TIMissionCondition_HasIntelOnCouncilorSecrets : TIMissionCondition
{
	// Token: 0x06000616 RID: 1558 RVA: 0x0001C294 File Offset: 0x0001A494
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.isCouncilorState)
		{
			return "TIMissionCondition_GenericFail";
		}
		TICouncilorState ref_councilor = possibleTarget.ref_councilor;
		if (((ref_councilor != null) ? ref_councilor.faction : null) != null && councilor.faction.HasIntelOnCouncilorSecrets(ref_councilor))
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
