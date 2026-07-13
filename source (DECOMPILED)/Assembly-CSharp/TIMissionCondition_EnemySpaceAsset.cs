using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200019E RID: 414
public class TIMissionCondition_EnemySpaceAsset : TIMissionCondition
{
	// Token: 0x0600060C RID: 1548 RVA: 0x0001C0B8 File Offset: 0x0001A2B8
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.isSpaceShipState && !possibleTarget.ref_ship.faction.permanentAlly(councilor.faction))
		{
			return "_Pass";
		}
		if (possibleTarget.isHabState && !possibleTarget.ref_hab.faction.permanentAlly(councilor.faction))
		{
			return "_Pass";
		}
		return base.GetType().Name;
	}
}
