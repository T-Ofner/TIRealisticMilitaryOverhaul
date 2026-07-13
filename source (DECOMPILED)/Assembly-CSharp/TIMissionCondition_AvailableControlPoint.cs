using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000184 RID: 388
public class TIMissionCondition_AvailableControlPoint : TIMissionCondition
{
	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001B20B File Offset: 0x0001940B
	public override List<string> feedback
	{
		get
		{
			return new List<string> { "TIMissionCondition_AvailableControlPoint", "TIMissionCondition_AvailableControlPoint2" };
		}
	}

	// Token: 0x060005D4 RID: 1492 RVA: 0x0001B228 File Offset: 0x00019428
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		TINationState ref_nation = possibleTarget.ref_nation;
		if (ref_nation.NumNativeControlPoints <= 0)
		{
			return "TIMissionCondition_AvailableControlPoint";
		}
		if (ref_nation.NumNativeControlPoints != 1)
		{
			return "_Pass";
		}
		if (ref_nation.executiveControlPoint.CanBeAttacked(councilor.faction))
		{
			return "_Pass";
		}
		return "TIMissionCondition_AvailableControlPoint2";
	}
}
