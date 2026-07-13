using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001A6 RID: 422
public class TIMissionCondition_MyFactionCouncilor : TIMissionCondition
{
	// Token: 0x0600061E RID: 1566 RVA: 0x0001C387 File Offset: 0x0001A587
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.isCouncilorState && possibleTarget.ref_councilor.faction == councilor.faction && councilor != possibleTarget)
		{
			return "_Pass";
		}
		return "TIMissionCondition_MyFactionCouncilor";
	}
}
