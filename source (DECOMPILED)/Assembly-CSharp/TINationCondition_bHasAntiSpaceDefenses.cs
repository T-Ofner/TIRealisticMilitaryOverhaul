using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000065 RID: 101
public class TINationCondition_bHasAntiSpaceDefenses : TINationCondition
{
	// Token: 0x06000280 RID: 640 RVA: 0x00010E11 File Offset: 0x0000F011
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000281 RID: 641 RVA: 0x00010E19 File Offset: 0x0000F019
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.hasAntiSpaceDefenses > 0, TIUtilities.GetBoolValue(this.strValue));
	}
}
