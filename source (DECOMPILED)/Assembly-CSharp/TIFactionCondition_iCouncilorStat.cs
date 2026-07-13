using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000A6 RID: 166
public class TIFactionCondition_iCouncilorStat : TIFactionCondition
{
	// Token: 0x17000065 RID: 101
	// (get) Token: 0x0600033D RID: 829 RVA: 0x00012462 File Offset: 0x00010662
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

	// Token: 0x0600033E RID: 830 RVA: 0x00012490 File Offset: 0x00010690
	public override bool PassesCondition(TIGameState state)
	{
		CouncilorAttribute councilorAttribute = this.strIdx.ToEnum(CouncilorAttribute.None);
		return state.ref_faction != null && councilorAttribute != CouncilorAttribute.None && TICondition.PassesComparison(this.sign, state.ref_faction.GetMaxCouncilorStat(councilorAttribute, false, null), (float)TIUtilities.GetIntValue(this.strValue));
	}
}
