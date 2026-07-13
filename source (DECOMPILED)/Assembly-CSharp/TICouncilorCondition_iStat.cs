using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000E3 RID: 227
public class TICouncilorCondition_iStat : TICouncilorCondition
{
	// Token: 0x1700007B RID: 123
	// (get) Token: 0x060003DF RID: 991 RVA: 0x00013C87 File Offset: 0x00011E87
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

	// Token: 0x060003E0 RID: 992 RVA: 0x00013CB4 File Offset: 0x00011EB4
	public override bool PassesCondition(TIGameState state)
	{
		CouncilorAttribute councilorAttribute = this.strIdx.ToEnum(CouncilorAttribute.None);
		TICouncilorState ref_councilor = state.ref_councilor;
		return ref_councilor != null && councilorAttribute != CouncilorAttribute.None && TICondition.PassesComparison(this.sign, ref_councilor.GetAttribute(councilorAttribute, true, true, true, false, false, false), TIUtilities.GetIntValue(this.strValue));
	}
}
