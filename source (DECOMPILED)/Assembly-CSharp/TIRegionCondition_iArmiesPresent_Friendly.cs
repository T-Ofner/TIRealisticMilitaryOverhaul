using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000087 RID: 135
public class TIRegionCondition_iArmiesPresent_Friendly : TIRegionCondition
{
	// Token: 0x060002DA RID: 730 RVA: 0x0001174F File Offset: 0x0000F94F
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.NumArmiesPresent(true, true, false, false), TIUtilities.GetIntValue(this.strValue));
	}
}
