using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000D2 RID: 210
public class TICouncilorCondition_bInHomeNation : TICouncilorCondition
{
	// Token: 0x060003AD RID: 941 RVA: 0x0001337A File Offset: 0x0001157A
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x060003AE RID: 942 RVA: 0x00013384 File Offset: 0x00011584
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.homeNation == state.ref_councilor.ref_nation, TIUtilities.GetBoolValue(this.strValue));
	}

	// Token: 0x060003AF RID: 943 RVA: 0x000133D4 File Offset: 0x000115D4
	public override bool TargetPassesCondition(TIGameState state, TIGameState targetedState)
	{
		TINationState tinationState;
		if (!targetedState.isCouncilorState)
		{
			tinationState = targetedState.ref_nation;
		}
		else
		{
			TIGameState tigameState = TIMissionPhaseState.CouncilorLastKnownLocation(state.ref_faction, targetedState.ref_councilor);
			tinationState = ((tigameState != null) ? tigameState.ref_nation : null);
		}
		TINationState tinationState2 = tinationState;
		return state.ref_councilor != null && tinationState2 != null && TICondition.PassesComparison(this.sign, state.ref_councilor.homeNation == tinationState2, TIUtilities.GetBoolValue(this.strValue));
	}
}
