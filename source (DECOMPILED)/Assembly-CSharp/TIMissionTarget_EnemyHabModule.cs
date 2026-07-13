using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000271 RID: 625
public class TIMissionTarget_EnemyHabModule : MissionTarget<TIHabModuleState>
{
	// Token: 0x06000833 RID: 2099 RVA: 0x000267F0 File Offset: 0x000249F0
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x06000834 RID: 2100 RVA: 0x000267F8 File Offset: 0x000249F8
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		List<string> list = new List<string>();
		if (target.isHabModuleState && target.ref_faction != councilor.faction)
		{
			TIHabModuleState ref_habModule = target.ref_habModule;
			using (List<TIMissionCondition>.Enumerator enumerator = mission.conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIMissionCondition timissionCondition = enumerator.Current;
					list.Add(timissionCondition.CanTarget(councilor, ref_habModule));
				}
				return list;
			}
		}
		list.Add("_Fail");
		return list;
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x00026888 File Offset: 0x00024A88
	public override IEnumerable<TIHabModuleState> GetAllPotentialTargets(TIFactionState faction)
	{
		return faction.KnownHabs.SelectMany<TIHabState, TIHabModuleState>((TIHabState x) => x.OkayModules());
	}

	// Token: 0x06000836 RID: 2102 RVA: 0x000268B4 File Offset: 0x00024AB4
	public override IList<TIHabModuleState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TIHabModuleState> list = new List<TIHabModuleState>();
		foreach (TIHabModuleState tihabModuleState in this.GetAllPotentialTargets(councilor.faction))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tihabModuleState)))
			{
				list.Add(tihabModuleState);
			}
		}
		return list;
	}
}
