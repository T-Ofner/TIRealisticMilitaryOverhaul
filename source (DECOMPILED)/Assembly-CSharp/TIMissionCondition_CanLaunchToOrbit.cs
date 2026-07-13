using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000190 RID: 400
public class TIMissionCondition_CanLaunchToOrbit : TIMissionCondition
{
	// Token: 0x060005EE RID: 1518 RVA: 0x0001B733 File Offset: 0x00019933
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if ((councilor.isHuman && councilor.OnEarth) || councilor.AtABase)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
