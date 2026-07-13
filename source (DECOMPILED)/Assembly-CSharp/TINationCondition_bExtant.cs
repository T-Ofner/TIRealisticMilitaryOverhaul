using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000063 RID: 99
public class TINationCondition_bExtant : TINationCondition
{
	// Token: 0x06000279 RID: 633 RVA: 0x00010D4B File Offset: 0x0000EF4B
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x0600027A RID: 634 RVA: 0x00010D53 File Offset: 0x0000EF53
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.extant, TIUtilities.GetBoolValue(this.strValue));
	}
}
