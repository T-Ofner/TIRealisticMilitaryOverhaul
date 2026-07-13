using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000267 RID: 615
public class TIMissionTarget_Councilor : MissionTarget<TICouncilorState>
{
	// Token: 0x06000801 RID: 2049 RVA: 0x000256D0 File Offset: 0x000238D0
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x06000802 RID: 2050 RVA: 0x000256D8 File Offset: 0x000238D8
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		TICouncilorState ref_councilor = target.ref_councilor;
		List<string> list = new List<string>();
		if (((ref_councilor != null) ? ref_councilor.faction : null) != null)
		{
			using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIMissionCondition timissionCondition = enumerator.Current;
					list.Add(timissionCondition.CanTarget(councilor, ref_councilor));
				}
				return list;
			}
		}
		list.Add("_Fail");
		return list;
	}

	// Token: 0x06000803 RID: 2051 RVA: 0x00025760 File Offset: 0x00023960
	public override IEnumerable<TICouncilorState> GetAllPotentialTargets(TIFactionState faction = null)
	{
		return GameStateManager.AllFactions().SelectMany<TIFactionState, TICouncilorState>((TIFactionState x) => x.councilors);
	}

	// Token: 0x06000804 RID: 2052 RVA: 0x0002578C File Offset: 0x0002398C
	public override IList<TICouncilorState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TICouncilorState> list = new List<TICouncilorState>();
		foreach (TICouncilorState ticouncilorState in this.GetAllPotentialTargets(null))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, ticouncilorState)))
			{
				list.Add(ticouncilorState);
			}
		}
		return list;
	}
}
