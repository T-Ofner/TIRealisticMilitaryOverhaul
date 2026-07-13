using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000080 RID: 128
public class TIRegionCondition_bBorderRegion : TIRegionCondition
{
	// Token: 0x060002CC RID: 716 RVA: 0x000115A2 File Offset: 0x0000F7A2
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.BorderWithAnotherNation(false), TIUtilities.GetBoolValue(this.strValue));
	}
}
