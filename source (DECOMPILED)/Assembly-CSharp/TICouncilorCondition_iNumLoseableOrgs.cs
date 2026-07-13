using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000DE RID: 222
public class TICouncilorCondition_iNumLoseableOrgs : TICouncilorCondition
{
	// Token: 0x1700007A RID: 122
	// (get) Token: 0x060003D4 RID: 980 RVA: 0x00013B11 File Offset: 0x00011D11
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x00013B26 File Offset: 0x00011D26
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.GetLoseableOrgs().Count, TIUtilities.GetIntValue(this.strValue));
	}
}
