using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001BB RID: 443
public class TIMissionCondition_SufficientMissionControl : TIMissionCondition
{
	// Token: 0x0600064C RID: 1612 RVA: 0x0001D09C File Offset: 0x0001B29C
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		int missionControlBalance = councilor.faction.MissionControlBalance;
		if (possibleTarget.isHabState)
		{
			int num = possibleTarget.ref_hab.MissionControlCost(true, possibleTarget.ref_hab.coreFaction);
			if (num <= 0 || missionControlBalance >= num)
			{
				return "_Pass";
			}
		}
		else if (possibleTarget.isSpaceShipState)
		{
			int missionControlConsumption = possibleTarget.ref_ship.missionControlConsumption;
			if (missionControlConsumption <= 0 || missionControlBalance >= missionControlConsumption)
			{
				return "_Pass";
			}
		}
		return "TIMissionCondition_SufficientMissionControl";
	}
}
