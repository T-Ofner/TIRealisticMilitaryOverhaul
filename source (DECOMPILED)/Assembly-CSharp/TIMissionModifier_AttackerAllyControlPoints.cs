using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000208 RID: 520
public class TIMissionModifier_AttackerAllyControlPoints : TIMissionModifier
{
	// Token: 0x06000704 RID: 1796 RVA: 0x00021FD8 File Offset: 0x000201D8
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		TINationState tinationState = TIMissionModifier.ObjectToNation(attackingCouncilor.faction, target);
		if (tinationState == null)
		{
			return 0f;
		}
		float num = 0f;
		float num2 = 0f;
		TIFactionState faction = attackingCouncilor.faction;
		foreach (TINationState tinationState2 in tinationState.allies)
		{
			foreach (TIControlPoint ticontrolPoint in tinationState2.controlPoints)
			{
				num += 1f;
				if (ticontrolPoint.faction == faction && !ticontrolPoint.benefitsDisabled && (tinationState2.GDP > tinationState.GDP || (tinationState.inFederation && tinationState.federation == tinationState2.federation)))
				{
					num2 += 1f;
				}
			}
		}
		if (num <= 0f)
		{
			return 0f;
		}
		return num2 / num * this.maxValueFromAttackerAllyControlPoints;
	}

	// Token: 0x0400060B RID: 1547
	public float maxValueFromAttackerAllyControlPoints = 6f;
}
