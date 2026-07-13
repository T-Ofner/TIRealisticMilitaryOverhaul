using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000189 RID: 393
public class TIMissionCondition_EnemyControlPointsInNation : TIMissionCondition
{
	// Token: 0x060005DE RID: 1502 RVA: 0x0001B31F File Offset: 0x0001951F
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.ref_nation.TotalOwningFaction == councilor.faction)
		{
			return base.GetType().Name;
		}
		return "_Pass";
	}
}
