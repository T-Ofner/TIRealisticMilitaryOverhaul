using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000262 RID: 610
public class TIMissionTarget_Army : MissionTarget<TIArmyState>
{
	// Token: 0x060007E8 RID: 2024 RVA: 0x00024F74 File Offset: 0x00023174
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x00024F7C File Offset: 0x0002317C
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		TIArmyState ref_army = target.ref_army;
		List<string> list = new List<string>();
		foreach (TIMissionCondition timissionCondition in mission.conditions)
		{
			list.Add(timissionCondition.CanTarget(councilor, ref_army));
		}
		return list;
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x00024FE4 File Offset: 0x000231E4
	public override IList<TIArmyState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TIArmyState> list = new List<TIArmyState>();
		foreach (TIArmyState tiarmyState in this.GetAllPotentialTargets(null))
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tiarmyState)))
			{
				list.Add(tiarmyState);
			}
		}
		return list;
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x0002504C File Offset: 0x0002324C
	public override IEnumerable<TIArmyState> GetAllPotentialTargets(TIFactionState faction = null)
	{
		return GameStateManager.AllExtantNations().SelectMany<TINationState, TIArmyState>((TINationState x) => x.armies);
	}
}
