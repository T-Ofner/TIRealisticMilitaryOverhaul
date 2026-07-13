using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200019B RID: 411
public class TIMissionCondition_ExtractionTarget : TIMissionCondition
{
	// Token: 0x06000605 RID: 1541 RVA: 0x0001BF18 File Offset: 0x0001A118
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		TICouncilorState ref_councilor = possibleTarget.ref_councilor;
		if (ref_councilor.detained && ref_councilor.faction == councilor.faction && ref_councilor.detainingFaction != councilor.faction)
		{
			return "_Pass";
		}
		return "TIMissionCondition_ExtractionTarget";
	}
}
