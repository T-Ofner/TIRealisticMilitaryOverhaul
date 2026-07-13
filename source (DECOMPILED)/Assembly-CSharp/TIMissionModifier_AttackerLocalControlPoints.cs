using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000204 RID: 516
public class TIMissionModifier_AttackerLocalControlPoints : TIMissionModifier
{
	// Token: 0x060006FC RID: 1788 RVA: 0x00021D6C File Offset: 0x0001FF6C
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
		return num / num2 * 6f;
	}

	// Token: 0x04000607 RID: 1543
	private const float maxValueFromAttackerLocalControlPoints = 6f;
}
