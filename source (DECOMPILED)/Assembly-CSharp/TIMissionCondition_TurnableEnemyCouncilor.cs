using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000199 RID: 409
public class TIMissionCondition_TurnableEnemyCouncilor : TIMissionCondition
{
	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x06000600 RID: 1536 RVA: 0x0001BDEA File Offset: 0x00019FEA
	public override List<string> feedback
	{
		get
		{
			return new List<string> { "TIMissionCondition_TurnableEnemyCouncilor2", "TIMissionCondition_TurnableEnemyCouncilor" };
		}
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x0001BE08 File Offset: 0x0001A008
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.isCouncilorState)
		{
			return "TIMissionCondition_GenericFail";
		}
		TICouncilorState ref_councilor = possibleTarget.ref_councilor;
		if (!(ref_councilor.faction != councilor.faction) || !ref_councilor.isHuman || !(ref_councilor.faction != null))
		{
			return "TIMissionCondition_TurnableEnemyCouncilor";
		}
		if (ref_councilor.agentForFaction != councilor.faction && !councilor.faction.factionsCompromised.Contains(ref_councilor.faction))
		{
			return "_Pass";
		}
		return "TIMissionCondition_TurnableEnemyCouncilor2";
	}
}
