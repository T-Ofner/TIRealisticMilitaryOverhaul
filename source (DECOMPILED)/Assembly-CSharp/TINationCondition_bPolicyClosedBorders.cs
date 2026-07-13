using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000067 RID: 103
public class TINationCondition_bPolicyClosedBorders : TINationCondition
{
	// Token: 0x06000286 RID: 646 RVA: 0x00010EAA File Offset: 0x0000F0AA
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000287 RID: 647 RVA: 0x00010EB2 File Offset: 0x0000F0B2
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.policy_closedBorders, TIUtilities.GetBoolValue(this.strValue));
	}
}
