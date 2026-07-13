using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200026F RID: 623
public class TIMissionTarget_RegionBase : MissionTarget<TIGameState>
{
	// Token: 0x06000829 RID: 2089 RVA: 0x000264D4 File Offset: 0x000246D4
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x000264DC File Offset: 0x000246DC
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		List<string> list = new List<string>();
		if (target.isRegionState)
		{
			TIRegionState ref_region = target.ref_region;
			using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIMissionCondition timissionCondition = enumerator.Current;
					list.Add(timissionCondition.CanTarget(councilor, ref_region));
				}
				return list;
			}
		}
		if (target.isHabState && target.ref_hab.IsBase)
		{
			TIHabState ref_hab = target.ref_hab;
			foreach (TIMissionCondition timissionCondition2 in mission.conditions)
			{
				list.Add(timissionCondition2.CanTarget(councilor, ref_hab));
			}
		}
		return list;
	}

	// Token: 0x0600082B RID: 2091 RVA: 0x000265B8 File Offset: 0x000247B8
	public override IEnumerable<TIGameState> GetAllPotentialTargets(TIFactionState faction)
	{
		List<TIGameState> list = new List<TIGameState>();
		list.AddRange(faction.KnownBases);
		list.AddRange(GameStateManager.AllRegions());
		return list;
	}

	// Token: 0x0600082C RID: 2092 RVA: 0x000265D8 File Offset: 0x000247D8
	public override IList<TIGameState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TIGameState> list = new List<TIGameState>();
		foreach (TIGameState tigameState in this.GetAllPotentialTargets(councilor.faction))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tigameState)))
			{
				list.Add(tigameState);
			}
		}
		return list;
	}
}
