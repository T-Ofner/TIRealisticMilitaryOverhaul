using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000060 RID: 96
public class TINationCondition_bFederationLeader : TINationCondition
{
	// Token: 0x06000272 RID: 626 RVA: 0x00010C60 File Offset: 0x0000EE60
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000273 RID: 627 RVA: 0x00010C68 File Offset: 0x0000EE68
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && state.ref_nation.inFederation && TICondition.PassesComparison(this.sign, state.ref_nation == state.ref_nation.federation.leadNation, TIUtilities.GetBoolValue(this.strValue));
	}
}
