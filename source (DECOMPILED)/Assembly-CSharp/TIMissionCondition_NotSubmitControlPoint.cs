using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001AB RID: 427
public class TIMissionCondition_NotSubmitControlPoint : TIMissionCondition
{
	// Token: 0x06000628 RID: 1576 RVA: 0x0001C538 File Offset: 0x0001A738
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.ref_controlPoint.faction.IsAlienProxy)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
