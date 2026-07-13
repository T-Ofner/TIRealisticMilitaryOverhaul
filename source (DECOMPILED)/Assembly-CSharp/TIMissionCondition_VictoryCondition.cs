using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001BF RID: 447
public class TIMissionCondition_VictoryCondition : TIMissionCondition
{
	// Token: 0x06000654 RID: 1620 RVA: 0x0001D3C4 File Offset: 0x0001B5C4
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (councilor.ref_faction.unlockedVictoryObjective && councilor.ref_faction.victoryTemplate.AllVictoryConditionsMet(councilor.ref_faction))
		{
			return "_Pass";
		}
		return "TIMissionCondition_VictoryCondition";
	}
}
