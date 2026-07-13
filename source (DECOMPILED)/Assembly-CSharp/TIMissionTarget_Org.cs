using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000268 RID: 616
public class TIMissionTarget_Org : MissionTarget<TIOrgState>
{
	// Token: 0x06000806 RID: 2054 RVA: 0x000257FC File Offset: 0x000239FC
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x00025804 File Offset: 0x00023A04
	public override IEnumerable<TIOrgState> GetAllPotentialTargets(TIFactionState faction)
	{
		List<TIOrgState> list = new List<TIOrgState>();
		List<TIFactionState> list2 = GameStateManager.AllFactions().ToList<TIFactionState>();
		list2.Remove(faction);
		Func<TIFactionState, bool> <>9__1;
		Func<TIFactionState, bool> func;
		if ((func = <>9__1) == null)
		{
			func = (<>9__1 = (TIFactionState x) => !x.permanentAlly(faction));
		}
		foreach (TIFactionState tifactionState in list2.Where<TIFactionState>(func))
		{
			list.AddRange(tifactionState.unassignedOrgs);
			foreach (TICouncilorState ticouncilorState in tifactionState.councilors)
			{
				list.AddRange(ticouncilorState.orgs);
			}
		}
		return list.Where<TIOrgState>((TIOrgState x) => x.IsEligibleForFaction(faction));
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x00025900 File Offset: 0x00023B00
	public override IList<TIOrgState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TIOrgState> list = new List<TIOrgState>();
		foreach (TIOrgState tiorgState in this.GetAllPotentialTargets(councilor.faction))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tiorgState)))
			{
				list.Add(tiorgState);
			}
		}
		return list;
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x0002596C File Offset: 0x00023B6C
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		List<string> list = new List<string>();
		if (target.isOrgState)
		{
			using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIMissionCondition timissionCondition = enumerator.Current;
					list.Add(timissionCondition.CanTarget(councilor, target));
				}
				return list;
			}
		}
		list.Add("_Fail");
		return list;
	}
}
