using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200024F RID: 591
public class TIMissionModifier_NumSentinelModules : TIMissionModifier
{
	// Token: 0x060007A5 RID: 1957 RVA: 0x0002454F File Offset: 0x0002274F
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		return (float)attackingCouncilor.faction.stations.SelectMany<TIHabState, TIHabModuleState>((TIHabState x) => from x in x.ActiveModules()
			where x.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.SentinelModule)
			select x).Count<TIHabModuleState>();
	}
}
