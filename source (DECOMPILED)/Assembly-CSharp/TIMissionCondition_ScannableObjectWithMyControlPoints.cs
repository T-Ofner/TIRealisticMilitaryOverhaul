using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200018C RID: 396
public class TIMissionCondition_ScannableObjectWithMyControlPoints : TIMissionCondition
{
	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0001B467 File Offset: 0x00019667
	public override List<string> feedback
	{
		get
		{
			return new List<string> { "TIMissionCondition_ScannableObjectWithMyControlPoints1", "TIMissionCondition_ScannableObjectWithMyControlPoints2", "TIMissionCondition_ScannableObjectWithMyControlPoints3" };
		}
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x0001B490 File Offset: 0x00019690
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.isNationState)
		{
			if (possibleTarget.ref_nation.FactionsWithControlPoint.Contains(councilor.faction))
			{
				return "_Pass";
			}
			return "TIMissionCondition_ScannableObjectWithMyControlPoints1";
		}
		else if (possibleTarget.isHabState)
		{
			if (possibleTarget.ref_hab.faction == councilor.faction)
			{
				return "_Pass";
			}
			return "TIMissionCondition_ScannableObjectWithMyControlPoints2";
		}
		else
		{
			if (!possibleTarget.isSpaceShipState)
			{
				return "TIMissionCondition_GenericFail";
			}
			if (possibleTarget.ref_ship.fleet.faction == councilor.faction)
			{
				return "_Pass";
			}
			return "TIMissionCondition_ScannableObjectWithMyControlPoints3";
		}
	}
}
