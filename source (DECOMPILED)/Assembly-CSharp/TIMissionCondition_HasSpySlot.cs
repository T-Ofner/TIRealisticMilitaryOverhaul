using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001A5 RID: 421
public class TIMissionCondition_HasSpySlot : TIMissionCondition
{
	// Token: 0x0600061C RID: 1564 RVA: 0x0001C359 File Offset: 0x0001A559
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (councilor.faction.turnedCouncilors.Count < 2)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
