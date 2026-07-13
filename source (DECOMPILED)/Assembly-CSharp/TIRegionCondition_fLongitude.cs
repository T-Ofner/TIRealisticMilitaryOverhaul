using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000073 RID: 115
public class TIRegionCondition_fLongitude : TIRegionCondition_Numeric_NoSymbol
{
	// Token: 0x060002A6 RID: 678 RVA: 0x000111AB File Offset: 0x0000F3AB
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.longitude, TIUtilities.GetFloatValue(this.strValue));
	}
}
