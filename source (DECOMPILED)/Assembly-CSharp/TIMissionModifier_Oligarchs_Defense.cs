using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200023D RID: 573
public class TIMissionModifier_Oligarchs_Defense : TIMissionModifier
{
	// Token: 0x0600077D RID: 1917 RVA: 0x00023C34 File Offset: 0x00021E34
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
		if (target.ref_faction != null && attackingCouncilor.faction != target.ref_faction && ((tinationState != null) ? tinationState.GetControlPointTypeOwner(ControlPointType.Oligarchs) : null) == target.ref_faction)
		{
			bool? flag;
			if (tinationState == null)
			{
				flag = null;
			}
			else
			{
				TIControlPoint controlPointOfType = tinationState.GetControlPointOfType(ControlPointType.Oligarchs);
				flag = ((controlPointOfType != null) ? new bool?(!controlPointOfType.benefitsDisabled) : null);
			}
			bool? flag2 = flag;
			if (flag2.GetValueOrDefault())
			{
				return 3f;
			}
		}
		return 0f;
	}
}
