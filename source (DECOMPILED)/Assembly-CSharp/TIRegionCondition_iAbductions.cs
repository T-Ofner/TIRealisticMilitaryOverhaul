using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200007D RID: 125
public class TIRegionCondition_iAbductions : TIRegionCondition
{
	// Token: 0x060002C5 RID: 709 RVA: 0x000114B3 File Offset: 0x0000F6B3
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.abductions, TIUtilities.GetIntValue(this.strValue));
	}
}
