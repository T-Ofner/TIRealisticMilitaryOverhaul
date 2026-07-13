using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000186 RID: 390
public class TIMissionCondition_EnthrallableControlPoint : TIMissionCondition
{
	// Token: 0x060005D8 RID: 1496 RVA: 0x0001B2AE File Offset: 0x000194AE
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.ref_controlPoint.CanBeEnthralled())
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
