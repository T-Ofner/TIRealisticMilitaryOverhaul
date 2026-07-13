using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000071 RID: 113
public class TIRegionCondition_fLatitude : TIRegionCondition_Numeric_NoSymbol
{
	// Token: 0x060002A2 RID: 674 RVA: 0x00011130 File Offset: 0x0000F330
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.latitude, TIUtilities.GetFloatValue(this.strValue));
	}
}
