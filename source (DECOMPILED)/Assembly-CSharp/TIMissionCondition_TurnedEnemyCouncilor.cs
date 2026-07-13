using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001A8 RID: 424
public class TIMissionCondition_TurnedEnemyCouncilor : TIMissionCondition
{
	// Token: 0x06000622 RID: 1570 RVA: 0x0001C48B File Offset: 0x0001A68B
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.isCouncilorState && possibleTarget.ref_councilor.agentForFaction == councilor.faction)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
