using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000085 RID: 133
public class TIRegionCondition_iSecessionCandidates : TIRegionCondition
{
	// Token: 0x060002D6 RID: 726 RVA: 0x000116D0 File Offset: 0x0000F8D0
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.SecessionCandidates().Count<TINationState>(), TIUtilities.GetIntValue(this.strValue));
	}
}
