using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200006E RID: 110
public class TIRegionCondition_bIslandRegion : TIRegionCondition
{
	// Token: 0x06000298 RID: 664 RVA: 0x0001100A File Offset: 0x0000F20A
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00011012 File Offset: 0x0000F212
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.isIsland, TIUtilities.GetBoolValue(this.strValue));
	}
}
