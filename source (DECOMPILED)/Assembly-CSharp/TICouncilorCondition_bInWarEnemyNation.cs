using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000D5 RID: 213
public class TICouncilorCondition_bInWarEnemyNation : TICouncilorCondition
{
	// Token: 0x060003B7 RID: 951 RVA: 0x00013658 File Offset: 0x00011858
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && state.ref_councilor.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_councilor.ref_nation.wars.Contains(state.ref_councilor.homeNation), TIUtilities.GetBoolValue(this.strValue));
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x000136C0 File Offset: 0x000118C0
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
		return state.ref_councilor != null && tinationState2 != null && TICondition.PassesComparison(this.sign, tinationState2.wars.Contains(state.ref_councilor.homeNation), TIUtilities.GetBoolValue(this.strValue));
	}
}
