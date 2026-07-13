using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000083 RID: 131
public class TIRegionCondition_bIsOccupied : TIRegionCondition
{
	// Token: 0x060002D2 RID: 722 RVA: 0x00011655 File Offset: 0x0000F855
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.IsFullyOccupied(), TIUtilities.GetBoolValue(this.strValue));
	}
}
