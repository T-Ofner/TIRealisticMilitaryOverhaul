using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200020C RID: 524
public class TIMissionModifier_OwnedControlPoint : TIMissionModifier_StatBased
{
	// Token: 0x0600070E RID: 1806 RVA: 0x000223D4 File Offset: 0x000205D4
	public override float GetModifier(TICouncilorState attackingCouncilor, TIGameState target = null, float resourcesSpent = 0f, FactionResource resource = FactionResource.None)
	{
		float num = 0f;
		if (target.isControlPointState)
		{
			if (!target.ref_controlPoint.benefitsDisabled)
			{
				num = TIMissionModifier.CouncilCollectiveDefense(target.ref_faction, this.defenderAttribute) / 2f;
			}
		}
		else if (target.isHabState)
		{
			num = TIMissionModifier.CouncilCollectiveDefense(target.ref_faction, this.defenderAttribute) / 2f;
		}
		return num;
	}

	// Token: 0x170000FA RID: 250
	// (get) Token: 0x0600070F RID: 1807 RVA: 0x00022437 File Offset: 0x00020637
	public override string displayName
	{
		get
		{
			return string.Format(Loc.T(base.displayName), TIUtilities.GetAttributeString(this.defenderAttribute));
		}
	}
}
