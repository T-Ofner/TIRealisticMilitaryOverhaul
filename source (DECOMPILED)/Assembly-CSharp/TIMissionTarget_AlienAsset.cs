using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000264 RID: 612
public class TIMissionTarget_AlienAsset : MissionTarget<TIRegionAlienAssetState>
{
	// Token: 0x060007F2 RID: 2034 RVA: 0x0002517C File Offset: 0x0002337C
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x00025184 File Offset: 0x00023384
	public override IEnumerable<TIRegionAlienAssetState> GetAllPotentialTargets(TIFactionState faction = null)
	{
		return GameStateManager.AllRegions().SelectMany<TIRegionState, TIRegionAlienAssetState>((TIRegionState x) => x.alienAssets);
	}

	// Token: 0x060007F4 RID: 2036 RVA: 0x000251B0 File Offset: 0x000233B0
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		List<string> list = new List<string>();
		if (target.isRegionAlienFacility && !councilor.faction.permanentAlly(GameStateManager.AlienFaction()))
		{
			TIRegionAlienFacilityState ref_alienFacility = target.ref_alienFacility;
			if (ref_alienFacility.built && ref_alienFacility.VisibleToFaction(councilor.faction))
			{
				using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TIMissionCondition timissionCondition = enumerator.Current;
						list.Add(timissionCondition.CanTarget(councilor, ref_alienFacility));
					}
					return list;
				}
			}
			list.Add("_Fail");
		}
		else if (target.isRegionLandedUFO && !councilor.faction.permanentAlly(GameStateManager.AlienFaction()))
		{
			TIRegionUFOLandingState ref_UFOLanding = target.ref_UFOLanding;
			if (ref_UFOLanding.VisibleToFaction(councilor.faction))
			{
				using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TIMissionCondition timissionCondition2 = enumerator.Current;
						list.Add(timissionCondition2.CanTarget(councilor, ref_UFOLanding));
					}
					return list;
				}
			}
			list.Add("_Fail");
		}
		else if (target.isRegionXenoformingState)
		{
			TIRegionXenoformingState ref_xenoforming = target.ref_xenoforming;
			if (ref_xenoforming.xenoformingLevel > 0f && ref_xenoforming.VisibleToFaction(councilor.faction))
			{
				using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TIMissionCondition timissionCondition3 = enumerator.Current;
						list.Add(timissionCondition3.CanTarget(councilor, ref_xenoforming));
					}
					return list;
				}
			}
			list.Add("_Fail");
		}
		else
		{
			list.Add("_Fail");
		}
		return list;
	}

	// Token: 0x060007F5 RID: 2037 RVA: 0x0002537C File Offset: 0x0002357C
	public override IList<TIRegionAlienAssetState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TIRegionAlienAssetState> list = new List<TIRegionAlienAssetState>();
		foreach (TIRegionAlienAssetState tiregionAlienAssetState in this.GetAllPotentialTargets(null))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tiregionAlienAssetState)))
			{
				list.Add(tiregionAlienAssetState);
			}
		}
		return list;
	}
}
