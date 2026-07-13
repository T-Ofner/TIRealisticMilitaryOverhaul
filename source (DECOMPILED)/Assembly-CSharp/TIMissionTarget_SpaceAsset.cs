using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000269 RID: 617
public class TIMissionTarget_SpaceAsset : MissionTarget<TISpaceAssetState>
{
	// Token: 0x0600080B RID: 2059 RVA: 0x000259E8 File Offset: 0x00023BE8
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x000259F0 File Offset: 0x00023BF0
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		List<string> list = new List<string>();
		if (target.isHabState)
		{
			TIHabState ref_hab = target.ref_hab;
			using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIMissionCondition timissionCondition = enumerator.Current;
					list.Add(timissionCondition.CanTarget(councilor, ref_hab));
				}
				return list;
			}
		}
		if (target.isSpaceFleetState)
		{
			TISpaceFleetState ref_fleet = target.ref_fleet;
			using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIMissionCondition timissionCondition2 = enumerator.Current;
					list.Add(timissionCondition2.CanTarget(councilor, ref_fleet));
				}
				return list;
			}
		}
		list.Add("_Fail");
		return list;
	}

	// Token: 0x0600080D RID: 2061 RVA: 0x00025AC8 File Offset: 0x00023CC8
	public override IEnumerable<TISpaceAssetState> GetAllPotentialTargets(TIFactionState faction)
	{
		List<TISpaceAssetState> list = new List<TISpaceAssetState>();
		list.AddRange(faction.KnownHabs);
		list.AddRange(faction.KnownFleets);
		return list;
	}

	// Token: 0x0600080E RID: 2062 RVA: 0x00025AE8 File Offset: 0x00023CE8
	public override IList<TISpaceAssetState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TISpaceAssetState> list = new List<TISpaceAssetState>();
		foreach (TISpaceAssetState tispaceAssetState in this.GetAllPotentialTargets(councilor.faction))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tispaceAssetState)))
			{
				list.Add(tispaceAssetState);
			}
		}
		return list;
	}
}
