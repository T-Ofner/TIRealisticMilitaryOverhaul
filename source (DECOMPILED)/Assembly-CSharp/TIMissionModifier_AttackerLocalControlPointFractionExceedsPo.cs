using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000205 RID: 517
public class TIMissionModifier_AttackerLocalControlPointFractionExceedsPopularity : TIMissionModifier
{
	// Token: 0x060006FE RID: 1790 RVA: 0x00021DD0 File Offset: 0x0001FFD0
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		if (target == null)
		{
			return 0f;
		}
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState == null)
		{
			return 0f;
		}
		TIFactionState faction = attackingCouncilor.faction;
		float num = (float)tinationState.CountFactionControlPoints(faction, false, true, true);
		float num2 = (float)tinationState.numControlPoints;
		float num3 = num / num2;
		float publicOpinionOfFaction = tinationState.GetPublicOpinionOfFaction(faction);
		float num4 = num3 - publicOpinionOfFaction;
		if (num4 <= 0f)
		{
			return 0f;
		}
		return num4 * 24f;
	}

	// Token: 0x04000608 RID: 1544
	private const float maxValue = 24f;
}
