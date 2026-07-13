using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000260 RID: 608
public class TIMissionTarget_Nation : MissionTarget<TINationState>
{
	// Token: 0x060007DE RID: 2014 RVA: 0x00024D83 File Offset: 0x00022F83
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x00024D8C File Offset: 0x00022F8C
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		List<string> list = new List<string>();
		if (target.isNationState && target.ref_nation.extant)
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
		list.Add("_Fail");
		return list;
	}

	// Token: 0x060007E0 RID: 2016 RVA: 0x00024E14 File Offset: 0x00023014
	public override IEnumerable<TINationState> GetAllPotentialTargets(TIFactionState faction = null)
	{
		return GameStateManager.AllExtantNations();
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x00024E1C File Offset: 0x0002301C
	public override IList<TINationState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TINationState> list = new List<TINationState>();
		foreach (TINationState tinationState in this.GetAllPotentialTargets(null))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tinationState)))
			{
				list.Add(tinationState);
			}
		}
		return list;
	}
}
