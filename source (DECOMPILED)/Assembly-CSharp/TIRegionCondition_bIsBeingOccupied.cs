using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000082 RID: 130
public class TIRegionCondition_bIsBeingOccupied : TIRegionCondition
{
	// Token: 0x060002D0 RID: 720 RVA: 0x0001161A File Offset: 0x0000F81A
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.OccupiedOrOccupationUnderway(), TIUtilities.GetBoolValue(this.strValue));
	}
}
