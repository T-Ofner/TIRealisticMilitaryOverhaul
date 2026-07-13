using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200026E RID: 622
public class TIMissionTarget_EnemyProjectLocation : MissionTarget<TIGameState>
{
	// Token: 0x06000824 RID: 2084 RVA: 0x000262A4 File Offset: 0x000244A4
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x06000825 RID: 2085 RVA: 0x000262AC File Offset: 0x000244AC
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		List<string> list = new List<string>();
		if (target.isHabState && target.ref_faction != councilor.faction)
		{
			TIHabState ref_hab = target.ref_hab;
			if (ref_hab.GetNetCurrentMonthlyIncome(ref_hab.ref_faction, FactionResource.Projects, true, false) > 0f)
			{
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
			list.Add("_Fail");
		}
		else if (target.isCouncilorState)
		{
			TICouncilorState ref_councilor = target.ref_councilor;
			if (ref_councilor.faction != null && ref_councilor.faction != councilor.faction && councilor.faction.GetIntel(ref_councilor) >= TemplateManager.global.intelToSeeCouncilorBasicData)
			{
				using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TIMissionCondition timissionCondition2 = enumerator.Current;
						list.Add(timissionCondition2.CanTarget(councilor, ref_councilor));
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

	// Token: 0x06000826 RID: 2086 RVA: 0x00026410 File Offset: 0x00024610
	public override IEnumerable<TIGameState> GetAllPotentialTargets(TIFactionState faction)
	{
		List<TIGameState> list = new List<TIGameState>();
		list.AddRange(faction.KnownHabs);
		list.AddRange(GameStateManager.AllFactions().SelectMany<TIFactionState, TICouncilorState>((TIFactionState x) => x.councilors));
		return list;
	}

	// Token: 0x06000827 RID: 2087 RVA: 0x00026460 File Offset: 0x00024660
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
