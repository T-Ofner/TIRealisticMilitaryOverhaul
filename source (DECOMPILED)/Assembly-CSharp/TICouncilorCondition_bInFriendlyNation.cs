using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000D3 RID: 211
public class TICouncilorCondition_bInFriendlyNation : TICouncilorCondition
{
	// Token: 0x060003B1 RID: 945 RVA: 0x00013458 File Offset: 0x00011658
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.homeNation == state.ref_councilor.ref_nation || state.ref_councilor.homeNation.allies.Contains(state.ref_councilor.ref_nation), TIUtilities.GetBoolValue(this.strValue));
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x000134CC File Offset: 0x000116CC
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
		return state.ref_councilor != null && tinationState2 != null && TICondition.PassesComparison(this.sign, state.ref_councilor.homeNation == tinationState2 || state.ref_councilor.homeNation.allies.Contains(tinationState2), TIUtilities.GetBoolValue(this.strValue));
	}
}
