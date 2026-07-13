using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200018B RID: 395
public class TIMissionCondition_DefendableAsset : TIMissionCondition
{
	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0001B398 File Offset: 0x00019598
	public override List<string> feedback
	{
		get
		{
			return new List<string> { "TIMissionCondition_DefendableAsset", "TIMissionCondition_ScannableObjectWithMyControlPoints2", "TIMissionCondition_ScannableObjectWithMyControlPoints3" };
		}
	}

	// Token: 0x060005E3 RID: 1507 RVA: 0x0001B3C0 File Offset: 0x000195C0
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.isNationState)
		{
			if (possibleTarget.ref_nation.FactionControlPoints(councilor.faction, false, false, true).Count > 0)
			{
				return "_Pass";
			}
			return "TIMissionCondition_DefendableAsset";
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
