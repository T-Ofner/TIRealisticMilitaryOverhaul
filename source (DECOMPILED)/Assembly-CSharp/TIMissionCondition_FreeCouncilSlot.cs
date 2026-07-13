using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001A9 RID: 425
public class TIMissionCondition_FreeCouncilSlot : TIMissionCondition
{
	// Token: 0x06000624 RID: 1572 RVA: 0x0001C4C8 File Offset: 0x0001A6C8
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		TIFactionState faction = councilor.faction;
		if (faction.councilors.Count < faction.maxCouncilSize)
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
