using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000081 RID: 129
public class TIRegionCondition_bBorderRegionWithEnemy : TIRegionCondition
{
	// Token: 0x060002CE RID: 718 RVA: 0x000115DE File Offset: 0x0000F7DE
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.BorderWithAnotherNation(true), TIUtilities.GetBoolValue(this.strValue));
	}
}
