using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000272 RID: 626
public class TIMissionTarget_VictoryMissionTarget : MissionTarget<TIGameState>
{
	// Token: 0x06000838 RID: 2104 RVA: 0x00026928 File Offset: 0x00024B28
	public override TIFactionState GetRelevantFaction(TIGameState target)
	{
		return target.ref_faction;
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x00026930 File Offset: 0x00024B30
	public static bool IsVictoryTarget(TIObjectiveTemplate victoryObjective, TIGameState target)
	{
		switch (victoryObjective.targetMissionTarget)
		{
		case ObjectiveMissionTargetType.AlienHQ:
			return target.isHabModuleState && target.ref_habModule.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.AlienWormhole);
		case ObjectiveMissionTargetType.NewYorkRegion:
			return target.isRegionState && target.ref_region.mapRegionTemplateName == "map_NewYork";
		case ObjectiveMissionTargetType.EscapeLaunchSite:
			return target.isHabModuleState && target.ref_habModule.active && target.ref_habModule.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.InterstellarLaunchModule);
		case ObjectiveMissionTargetType.AppeaseSentinel:
			return target.isHabModuleState && target.ref_habModule.active && target.ref_habModule.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.SentinelModule);
		default:
			return false;
		}
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x00026A03 File Offset: 0x00024C03
	private TIObjectiveTemplate GetVictoryObjective(TIFactionState faction)
	{
		return faction.GetObjectivesByType(ObjectiveType.Victory).FirstOrDefault<TIObjectiveTemplate>();
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x00026A14 File Offset: 0x00024C14
	public override List<string> ValidateSingleTarget(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
	{
		List<string> list = new List<string>();
		if (TIMissionTarget_VictoryMissionTarget.IsVictoryTarget(this.GetVictoryObjective(councilor.ref_faction), target))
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

	// Token: 0x0600083C RID: 2108 RVA: 0x00026A94 File Offset: 0x00024C94
	public override IEnumerable<TIGameState> GetAllPotentialTargets(TIFactionState faction)
	{
		switch (this.GetVictoryObjective(faction).targetMissionTarget)
		{
		case ObjectiveMissionTargetType.AlienHQ:
		case ObjectiveMissionTargetType.EscapeLaunchSite:
		case ObjectiveMissionTargetType.AppeaseSentinel:
			return faction.KnownHabs.SelectMany<TIHabState, TIHabModuleState>((TIHabState x) => x.OkayModules());
		case ObjectiveMissionTargetType.NewYorkRegion:
			return GameStateManager.AllRegions();
		default:
			return new List<TIGameState>();
		}
	}

	// Token: 0x0600083D RID: 2109 RVA: 0x00026B00 File Offset: 0x00024D00
	public IEnumerable<TIGameState> GetVictoryTargets(TIFactionState faction)
	{
		TIObjectiveTemplate victoryObjective = this.GetVictoryObjective(faction);
		return from x in this.GetAllPotentialTargets(faction)
			where TIMissionTarget_VictoryMissionTarget.IsVictoryTarget(victoryObjective, x)
			select x;
	}

	// Token: 0x0600083E RID: 2110 RVA: 0x00026B38 File Offset: 0x00024D38
	public override IList<TIGameState> GetValidTargets(TIMissionTemplate mission, TICouncilorState councilor)
	{
		List<TIGameState> list = new List<TIGameState>();
		switch (councilor.ref_faction.GetObjectivesByType(ObjectiveType.Victory).FirstOrDefault<TIObjectiveTemplate>().targetMissionTarget)
		{
		case ObjectiveMissionTargetType.AlienHQ:
		case ObjectiveMissionTargetType.EscapeLaunchSite:
		case ObjectiveMissionTargetType.AppeaseSentinel:
		{
			using (List<TIHabModuleState>.Enumerator enumerator = councilor.faction.KnownHabs.SelectMany<TIHabState, TIHabModuleState>((TIHabState x) => x.OkayModules()).ToList<TIHabModuleState>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIHabModuleState tihabModuleState = enumerator.Current;
					if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tihabModuleState)))
					{
						list.Add(tihabModuleState);
					}
				}
				return list;
			}
			break;
		}
		case ObjectiveMissionTargetType.NewYorkRegion:
			break;
		default:
			return list;
		}
		foreach (TIRegionState tiregionState in GameStateManager.AllRegions())
		{
			if (base.ValidTarget(this.ValidateSingleTarget(mission, councilor, tiregionState)))
			{
				list.Add(tiregionState);
			}
		}
		return list;
	}
}
