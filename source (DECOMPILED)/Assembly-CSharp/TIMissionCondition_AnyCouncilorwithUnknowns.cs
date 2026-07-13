using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200019F RID: 415
public class TIMissionCondition_AnyCouncilorwithUnknowns : TIMissionCondition
{
	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x0600060E RID: 1550 RVA: 0x0001C124 File Offset: 0x0001A324
	public override List<string> feedback
	{
		get
		{
			return new List<string>
			{
				base.GetType().Name,
				new StringBuilder(base.GetType().Name).Append("2").ToString()
			};
		}
	}

	// Token: 0x0600060F RID: 1551 RVA: 0x0001C164 File Offset: 0x0001A364
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.isCouncilorState)
		{
			return "TIMissionCondition_GenericFail";
		}
		TICouncilorState ref_councilor = possibleTarget.ref_councilor;
		if (ref_councilor != null && ref_councilor.faction != null && councilor.faction.HasIntelOnCouncilorLocation(ref_councilor) && councilor != ref_councilor)
		{
			return "_Pass";
		}
		return new StringBuilder(base.GetType().Name).Append("2").ToString();
	}
}
