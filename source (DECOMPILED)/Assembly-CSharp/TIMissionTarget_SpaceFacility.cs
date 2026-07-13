using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000263 RID: 611
public class TIMissionTarget_SpaceFacility : MissionTarget<TIRegionSpaceFacilityState>
{
	// Token: 0x060007ED RID: 2029 RVA: 0x0002507F File Offset: 0x0002327F
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x00025088 File Offset: 0x00023288
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		TIRegionSpaceFacilityState ref_regionSpaceFacility = target.ref_regionSpaceFacility;
		List<string> list = new List<string>();
		if (ref_regionSpaceFacility.Extant())
		{
			using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIMissionCondition timissionCondition = enumerator.Current;
					list.Add(timissionCondition.CanTarget(councilor, ref_regionSpaceFacility));
				}
				return list;
			}
		}
		list.Add("_Fail");
		return list;
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x00025104 File Offset: 0x00023304
	public override IEnumerable<TIRegionSpaceFacilityState> GetAllPotentialTargets(TIFactionState faction = null)
	{
		return GameStateManager.IterateByClass<TIRegionSpaceFacilityState>(true);
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x0002510C File Offset: 0x0002330C
	public override IList<TIRegionSpaceFacilityState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TIRegionSpaceFacilityState> list = new List<TIRegionSpaceFacilityState>();
		foreach (TIRegionSpaceFacilityState tiregionSpaceFacilityState in this.GetAllPotentialTargets(null))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tiregionSpaceFacilityState)))
			{
				list.Add(tiregionSpaceFacilityState);
			}
		}
		return list;
	}
}
