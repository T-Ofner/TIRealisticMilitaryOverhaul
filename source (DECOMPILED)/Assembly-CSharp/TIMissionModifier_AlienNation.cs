using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000249 RID: 585
public class TIMissionModifier_AlienNation : TIMissionModifier_HideInCodex
{
	// Token: 0x06000796 RID: 1942 RVA: 0x0002431D File Offset: 0x0002251D
	public override bool ShowCondition(TIFactionState faction)
	{
		return GameStateManager.AlienNation().extant;
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x0002432C File Offset: 0x0002252C
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState;
		if (target.isCouncilorState)
		{
			tinationState = TIMissionPhaseState.CouncilorLastKnownLocation(attackingCouncilor.faction, target.ref_councilor).ref_nation;
		}
		else
		{
			tinationState = target.ref_nation;
		}
		if (tinationState != null && tinationState.alienNation)
		{
			return 6f;
		}
		return 0f;
	}
}
