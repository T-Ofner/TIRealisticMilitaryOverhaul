using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200019D RID: 413
public class TIMissionCondition_SpaceAssetNotInTransfer : TIMissionCondition
{
	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x06000609 RID: 1545 RVA: 0x0001C039 File Offset: 0x0001A239
	public override List<string> feedback
	{
		get
		{
			return new List<string> { "TIMissionCondition_SpaceAssetNotInTransfer", "TIMissionCondition_SpaceAssetNotInTransfer2" };
		}
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x0001C058 File Offset: 0x0001A258
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		if (possibleTarget.isSpaceShipState)
		{
			TISpaceFleetState fleet = possibleTarget.ref_ship.fleet;
			if (fleet != null && !fleet.transferAssigned)
			{
				return "_Pass";
			}
			return "TIMissionCondition_SpaceAssetNotInTransfer2";
		}
		else
		{
			if (possibleTarget.isHabState)
			{
				return "_Pass";
			}
			return base.GetType().Name;
		}
	}
}
