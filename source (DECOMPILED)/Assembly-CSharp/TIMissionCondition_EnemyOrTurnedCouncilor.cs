using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000197 RID: 407
public class TIMissionCondition_EnemyOrTurnedCouncilor : TIMissionCondition
{
	// Token: 0x060005FC RID: 1532 RVA: 0x0001BD0C File Offset: 0x00019F0C
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.isCouncilorState || !(possibleTarget != councilor))
		{
			return "TIMissionCondition_GenericFail";
		}
		TICouncilorState ref_councilor = possibleTarget.ref_councilor;
		TIFactionState faction = ref_councilor.faction;
		if (((faction != null && !faction.permanentAlly(councilor.faction)) || councilor.faction.GetViewofCouncilor(ref_councilor).turned) && councilor.faction.HasIntelOnCouncilorLocation(ref_councilor))
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
