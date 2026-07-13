using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000E5 RID: 229
public class TICouncilorCondition_iSpareOrgCapacity : TICouncilorCondition
{
	// Token: 0x1700007D RID: 125
	// (get) Token: 0x060003E5 RID: 997 RVA: 0x00013D96 File Offset: 0x00011F96
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x060003E6 RID: 998 RVA: 0x00013DAC File Offset: 0x00011FAC
	public override bool PassesCondition(TIGameState state)
	{
		TICouncilorState ref_councilor = state.ref_councilor;
		return ref_councilor != null && TICondition.PassesComparison(this.sign, ref_councilor.SpareCapacityForOrgs(), TIUtilities.GetIntValue(this.strValue));
	}
}
