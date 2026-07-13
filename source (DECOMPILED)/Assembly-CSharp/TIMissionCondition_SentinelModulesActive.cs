using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001BD RID: 445
public class TIMissionCondition_SentinelModulesActive : TIMissionCondition
{
	// Token: 0x06000650 RID: 1616 RVA: 0x0001D180 File Offset: 0x0001B380
	public override string CanTarget(TICouncilorState councilor, TIGameState possibleTarget)
	{
		foreach (TIHabState tihabState in councilor.faction.LEOStations)
		{
			if (tihabState.ActiveModules().Any<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.SentinelModule)))
			{
				return "_Pass";
			}
		}
		return "TIMissionCondition_SentinelModulesActive";
	}
}
