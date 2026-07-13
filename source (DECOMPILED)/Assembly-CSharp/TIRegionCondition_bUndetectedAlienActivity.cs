using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200008A RID: 138
public class TIRegionCondition_bUndetectedAlienActivity : TIRegionCondition
{
	// Token: 0x060002E1 RID: 737 RVA: 0x00011818 File Offset: 0x0000FA18
	public override bool PassesCondition(TIGameState state)
	{
		if (state.ref_region != null && state.ref_faction != null)
		{
			foreach (TICouncilorState ticouncilorState in GameStateManager.AlienFaction().councilors)
			{
				if (ticouncilorState.OnEarth && (ticouncilorState.ref_region == state.ref_region || ticouncilorState.ref_region.IsAdjacent(state.ref_region, false)))
				{
					TIMissionState timissionState = ticouncilorState.activeMission ?? ticouncilorState.completedMission;
					if (timissionState != null && state.ref_faction.CanDetectAlienMission(timissionState.missionTemplate) && !state.ref_region.alienActivity.VisibleToFaction(state.ref_faction))
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}
}
