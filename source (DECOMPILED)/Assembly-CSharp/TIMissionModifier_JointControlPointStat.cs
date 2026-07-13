using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200020A RID: 522
public class TIMissionModifier_JointControlPointStat : TIMissionModifier_StatBased
{
	// Token: 0x06000708 RID: 1800 RVA: 0x00022278 File Offset: 0x00020478
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		TINationState tinationState;
		if (target.isCouncilorState)
		{
			tinationState = TIMissionPhaseState.CouncilorLastKnownLocation(attackingCouncilor.faction, target.ref_councilor).ref_nation;
		}
		else
		{
			tinationState = target.ref_nation;
		}
		foreach (TIControlPoint ticontrolPoint in tinationState.controlPoints)
		{
			TIFactionState faction = ticontrolPoint.faction;
			if (faction != null && !ticontrolPoint.benefitsDisabled && attackingCouncilor.faction != faction)
			{
				num += TIMissionModifier.CouncilCollectiveDefense(faction, this.defenderAttribute) / 2f;
			}
		}
		num /= (float)tinationState.numControlPoints;
		float num2 = (float)((tinationState.FactionsWithControlPoint.Count - 1) / tinationState.numControlPoints);
		if (num2 > 0f)
		{
			num2 = 1f - 1f / num2;
			num *= num2;
		}
		return num;
	}

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x06000709 RID: 1801 RVA: 0x00022370 File Offset: 0x00020570
	public override string displayName
	{
		get
		{
			return string.Format(Loc.T(base.displayName), TIUtilities.GetAttributeString(this.defenderAttribute));
		}
	}
}
