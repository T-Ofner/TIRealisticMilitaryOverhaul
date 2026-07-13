using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200006D RID: 109
public class TIRegionCondition_bSeasonalCoast : TIRegionCondition
{
	// Token: 0x06000295 RID: 661 RVA: 0x00010FC4 File Offset: 0x0000F1C4
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00010FCC File Offset: 0x0000F1CC
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.oceanType == WorldOceanType.Seasonal, TIUtilities.GetBoolValue(this.strValue));
	}
}
