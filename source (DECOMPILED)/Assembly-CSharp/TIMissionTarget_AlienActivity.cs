using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000265 RID: 613
public class TIMissionTarget_AlienActivity : MissionTarget<TIRegionAlienEntityState>
{
	// Token: 0x060007F7 RID: 2039 RVA: 0x000253EC File Offset: 0x000235EC
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x060007F8 RID: 2040 RVA: 0x000253F4 File Offset: 0x000235F4
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		List<string> list = new List<string>();
		if (target.isRegionAlienActivity)
		{
			TIRegionAlienActivityState ref_regionAlienActivity = target.ref_regionAlienActivity;
			if (ref_regionAlienActivity.VisibleToFaction(councilor.faction))
			{
				using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TIMissionCondition timissionCondition = enumerator.Current;
						list.Add(timissionCondition.CanTarget(councilor, ref_regionAlienActivity));
					}
					return list;
				}
			}
			list.Add("_Fail");
		}
		else if (target.isRegionUFOCrashdown)
		{
			TIRegionUFOCrashdownState ref_UFOCrashdown = target.ref_UFOCrashdown;
			if (ref_UFOCrashdown.VisibleToFaction(councilor.faction))
			{
				using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TIMissionCondition timissionCondition2 = enumerator.Current;
						list.Add(timissionCondition2.CanTarget(councilor, ref_UFOCrashdown));
					}
					return list;
				}
			}
			list.Add("_Fail");
		}
		return list;
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x000254F8 File Offset: 0x000236F8
	public override IEnumerable<TIRegionAlienEntityState> GetAllPotentialTargets(TIFactionState faction = null)
	{
		return GameStateManager.AllRegions().SelectMany<TIRegionState, TIRegionAlienEntityState>((TIRegionState x) => x.alienActivities);
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x00025524 File Offset: 0x00023724
	public override IList<TIRegionAlienEntityState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TIRegionAlienEntityState> list = new List<TIRegionAlienEntityState>();
		foreach (TIRegionAlienEntityState tiregionAlienEntityState in this.GetAllPotentialTargets(null))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tiregionAlienEntityState)))
			{
				list.Add(tiregionAlienEntityState);
			}
		}
		return list;
	}
}
