using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000255 RID: 597
public class TIMissionModifier_HabStability : TIMissionModifier
{
	// Token: 0x060007B3 RID: 1971 RVA: 0x000246C4 File Offset: 0x000228C4
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		if (target.isHabState)
		{
			foreach (TIHabModuleState tihabModuleState in target.ref_hab.ActiveModules())
			{
				if (tihabModuleState.moduleTemplate.specialRules.Contains(HabModuleSpecialRule.Stability))
				{
					num += tihabModuleState.moduleTemplate.specialRulesValue;
				}
			}
		}
		return num;
	}
}
