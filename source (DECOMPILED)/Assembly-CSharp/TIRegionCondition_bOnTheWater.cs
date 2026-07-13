using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200006C RID: 108
public class TIRegionCondition_bOnTheWater : TIRegionCondition
{
	// Token: 0x06000292 RID: 658 RVA: 0x00010F81 File Offset: 0x0000F181
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00010F89 File Offset: 0x0000F189
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.onTheWater, TIUtilities.GetBoolValue(this.strValue));
	}
}
