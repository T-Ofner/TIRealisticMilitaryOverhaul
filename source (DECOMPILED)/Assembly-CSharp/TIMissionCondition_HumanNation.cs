using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000188 RID: 392
public class TIMissionCondition_HumanNation : TIMissionCondition
{
	// Token: 0x060005DC RID: 1500 RVA: 0x0001B2FD File Offset: 0x000194FD
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.ref_nation.alienNation)
		{
			return "_Pass";
		}
		return "TIMissionCondition_HumanNation";
	}
}
