using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000198 RID: 408
public class TIMissionCondition_EnemyCouncilor : TIMissionCondition
{
	// Token: 0x060005FE RID: 1534 RVA: 0x0001BD94 File Offset: 0x00019F94
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (!possibleTarget.isCouncilorState)
		{
			return "TIMissionCondition_GenericFail";
		}
		TIFactionState faction = possibleTarget.ref_councilor.faction;
		if (faction != null && !faction.permanentAlly(councilor.faction))
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
