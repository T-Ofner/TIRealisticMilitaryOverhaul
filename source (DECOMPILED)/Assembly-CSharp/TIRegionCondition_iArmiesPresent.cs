using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000086 RID: 134
public class TIRegionCondition_iArmiesPresent : TIRegionCondition
{
	// Token: 0x060002D8 RID: 728 RVA: 0x00011710 File Offset: 0x0000F910
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.NumArmiesPresent(true, true, true, false), TIUtilities.GetIntValue(this.strValue));
	}
}
