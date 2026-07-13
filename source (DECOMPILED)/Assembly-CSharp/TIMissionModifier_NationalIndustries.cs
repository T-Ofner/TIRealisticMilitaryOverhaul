using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200023E RID: 574
public class TIMissionModifier_NationalIndustries : TIMissionModifier
{
	// Token: 0x0600077F RID: 1919 RVA: 0x00023CF4 File Offset: 0x00021EF4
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
		if (((tinationState != null) ? tinationState.GetControlPointTypeOwner(ControlPointType.NationalIndustries) : null) == attackingCouncilor.faction)
		{
			bool? flag;
			if (tinationState == null)
			{
				flag = null;
			}
			else
			{
				TIControlPoint controlPointOfType = tinationState.GetControlPointOfType(ControlPointType.NationalIndustries);
				flag = ((controlPointOfType != null) ? new bool?(!controlPointOfType.benefitsDisabled) : null);
			}
			bool? flag2 = flag;
			if (flag2.GetValueOrDefault())
			{
				return TIGlobalConfig.globalConfig.TIMissionModifier_NationalIndustries;
			}
		}
		return 0f;
	}
}
