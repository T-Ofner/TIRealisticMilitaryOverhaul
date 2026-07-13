using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200007B RID: 123
public class TIRegionCondition_fXenoforming : TIRegionCondition
{
	// Token: 0x060002C1 RID: 705 RVA: 0x00011415 File Offset: 0x0000F615
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.xenoforming.xenoformingLevel, TIUtilities.GetFloatValue(this.strValue));
	}
}
