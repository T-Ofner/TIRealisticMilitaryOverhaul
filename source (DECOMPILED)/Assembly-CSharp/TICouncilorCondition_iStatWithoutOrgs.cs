using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000E4 RID: 228
public class TICouncilorCondition_iStatWithoutOrgs : TICouncilorCondition
{
	// Token: 0x1700007C RID: 124
	// (get) Token: 0x060003E2 RID: 994 RVA: 0x00013D0E File Offset: 0x00011F0E
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				TIUtilities.GetAttributeString(this.strIdx.ToEnum(CouncilorAttribute.None)),
				base.GetNumericComparisonString(false)
			};
		}
	}

	// Token: 0x060003E3 RID: 995 RVA: 0x00013D3C File Offset: 0x00011F3C
	public override bool PassesCondition(TIGameState state)
	{
		CouncilorAttribute councilorAttribute = this.strIdx.ToEnum(CouncilorAttribute.None);
		TICouncilorState ref_councilor = state.ref_councilor;
		return ref_councilor != null && councilorAttribute != CouncilorAttribute.None && TICondition.PassesComparison(this.sign, ref_councilor.GetAttribute(councilorAttribute, false, true, true, false, false, false), TIUtilities.GetIntValue(this.strValue));
	}
}
