using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000084 RID: 132
public class TIRegionCondition_iOccupations : TIRegionCondition
{
	// Token: 0x060002D4 RID: 724 RVA: 0x00011690 File Offset: 0x0000F890
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.occupations.Count<KeyValuePair<TINationState, float>>(), TIUtilities.GetIntValue(this.strValue));
	}
}
