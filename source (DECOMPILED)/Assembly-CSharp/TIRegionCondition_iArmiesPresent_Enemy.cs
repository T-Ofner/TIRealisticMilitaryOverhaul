using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000088 RID: 136
public class TIRegionCondition_iArmiesPresent_Enemy : TIRegionCondition
{
	// Token: 0x060002DC RID: 732 RVA: 0x0001178E File Offset: 0x0000F98E
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.NumArmiesPresent(false, false, true, false), TIUtilities.GetIntValue(this.strValue));
	}
}
