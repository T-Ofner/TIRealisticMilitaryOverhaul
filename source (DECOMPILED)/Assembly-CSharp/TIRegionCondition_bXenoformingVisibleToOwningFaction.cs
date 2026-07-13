using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200007C RID: 124
public class TIRegionCondition_bXenoformingVisibleToOwningFaction : TIRegionCondition
{
	// Token: 0x060002C3 RID: 707 RVA: 0x00011458 File Offset: 0x0000F658
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.xenoforming.VisibleToFaction(state.ref_region.nation.executiveFaction), TIUtilities.GetBoolValue(this.strValue));
	}
}
