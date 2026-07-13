using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000266 RID: 614
public class TIMissionTarget_OwnedControlPoint : MissionTarget<TIControlPoint>
{
	// Token: 0x060007FC RID: 2044 RVA: 0x00025594 File Offset: 0x00023794
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x0002559C File Offset: 0x0002379C
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		TIControlPoint ref_controlPoint = target.ref_controlPoint;
		List<string> list = new List<string>();
		bool? flag;
		if (ref_controlPoint == null)
		{
			flag = null;
		}
		else
		{
			TINationState nation = ref_controlPoint.nation;
			flag = ((nation != null) ? new bool?(nation.extant) : null);
		}
		bool? flag2 = flag;
		if (flag2.GetValueOrDefault() && ref_controlPoint.EnemyFactionControlPoint(councilor.faction))
		{
			using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIMissionCondition timissionCondition = enumerator.Current;
					list.Add(timissionCondition.CanTarget(councilor, ref_controlPoint));
				}
				return list;
			}
		}
		list.Add("_Fail");
		return list;
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x00025658 File Offset: 0x00023858
	public override IEnumerable<TIControlPoint> GetAllPotentialTargets(TIFactionState faction = null)
	{
		return GameStateManager.IterateByClass<TIControlPoint>(false);
	}

	// Token: 0x060007FF RID: 2047 RVA: 0x00025660 File Offset: 0x00023860
	public override IList<TIControlPoint> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TIControlPoint> list = new List<TIControlPoint>();
		foreach (TIControlPoint ticontrolPoint in this.GetAllPotentialTargets(null))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, ticontrolPoint)))
			{
				list.Add(ticontrolPoint);
			}
		}
		return list;
	}
}
