using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000252 RID: 594
public class TIMissionModifier_AlienCoordination : TIMissionModifier_HideInCodex
{
	// Token: 0x060007AB RID: 1963 RVA: 0x000245C2 File Offset: 0x000227C2
	public override bool ShowCondition(TIFactionState faction)
	{
		return faction.MilestoneCompleted(CampaignMilestone.AlienDiplomacy);
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x000245CC File Offset: 0x000227CC
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TIFactionState tifactionState = GameStateManager.AlienProxy();
		float num = TIEffectsState.SumEffectsModifiers(Context.DetectAlienActivity, tifactionState, 0f, null);
		if (tifactionState.MilestoneCompleted(CampaignMilestone.AlienDiplomacy))
		{
			num += 1f;
			if (TIEffectsState.CheckForAnyEffectInContext(Context.AlienRelationsEstablished, tifactionState))
			{
				num += 2f;
				if (TIEffectsState.CheckForAnyEffectInContext(Context.CanTransferTerritoryToAliens, tifactionState))
				{
					num += 3f;
				}
			}
		}
		return num;
	}
}
