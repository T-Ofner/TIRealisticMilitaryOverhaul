using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001A1 RID: 417
public class TIMissionCondition_BasicCouncilorIntelOrHab : TIMissionCondition
{
	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001C241 File Offset: 0x0001A441
	public override List<string> feedback
	{
		get
		{
			return new List<string> { "TIMissionCondition_BasicCouncilorIntel" };
		}
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x0001C253 File Offset: 0x0001A453
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.isCouncilorState)
		{
			return this.basicCouncilorIntelCondition.CanTarget(councilor, possibleTarget);
		}
		if (possibleTarget.isHabState)
		{
			return "_Pass";
		}
		return "TIMissionCondition_GenericFail";
	}

	// Token: 0x040005FA RID: 1530
	private TIMissionCondition_BasicCouncilorIntel basicCouncilorIntelCondition = new TIMissionCondition_BasicCouncilorIntel();
}
