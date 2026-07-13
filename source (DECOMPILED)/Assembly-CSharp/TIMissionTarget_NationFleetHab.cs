using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200026A RID: 618
public class TIMissionTarget_NationFleetHab : MissionTarget<TIGameState>
{
	// Token: 0x06000810 RID: 2064 RVA: 0x00025B5C File Offset: 0x00023D5C
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x00025B64 File Offset: 0x00023D64
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		List<string> list = new List<string>();
		if (target.isNationState)
		{
			TINationState ref_nation = target.ref_nation;
			using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIMissionCondition timissionCondition = enumerator.Current;
					list.Add(timissionCondition.CanTarget(councilor, ref_nation));
				}
				return list;
			}
		}
		if (target.isHabState)
		{
			TIHabState ref_hab = target.ref_hab;
			using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIMissionCondition timissionCondition2 = enumerator.Current;
					list.Add(timissionCondition2.CanTarget(councilor, ref_hab));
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
					TIMissionCondition timissionCondition3 = enumerator.Current;
					list.Add(timissionCondition3.CanTarget(councilor, ref_fleet));
				}
				return list;
			}
		}
		list.Add("_Fail");
		return list;
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x00025C9C File Offset: 0x00023E9C
	public override IEnumerable<TIGameState> GetAllPotentialTargets(TIFactionState faction)
	{
		List<TIGameState> list = new List<TIGameState>();
		list.AddRange(faction.KnownHabs);
		list.AddRange(GameStateManager.AllExtantNations());
		list.AddRange(faction.KnownFleets);
		return list;
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x00025CC8 File Offset: 0x00023EC8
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
