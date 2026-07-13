using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000261 RID: 609
public class TIMissionTarget_Region : MissionTarget<TIRegionState>
{
	// Token: 0x060007E3 RID: 2019 RVA: 0x00024E8C File Offset: 0x0002308C
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x00024E94 File Offset: 0x00023094
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		TIRegionState ref_region = target.ref_region;
		List<string> list = new List<string>();
		foreach (TIMissionCondition timissionCondition in mission.conditions)
		{
			list.Add(timissionCondition.CanTarget(councilor, ref_region));
		}
		return list;
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x00024EFC File Offset: 0x000230FC
	public override IEnumerable<TIRegionState> GetAllPotentialTargets(TIFactionState faction = null)
	{
		return GameStateManager.AllRegions();
	}

	// Token: 0x060007E6 RID: 2022 RVA: 0x00024F04 File Offset: 0x00023104
	public override IList<TIRegionState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TIRegionState> list = new List<TIRegionState>();
		foreach (TIRegionState tiregionState in this.GetAllPotentialTargets(null))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tiregionState)))
			{
				list.Add(tiregionState);
			}
		}
		return list;
	}
}
