using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000B0 RID: 176
public class TIFactionCondition_iTotalStat : TIFactionCondition
{
	// Token: 0x1700006A RID: 106
	// (get) Token: 0x0600035C RID: 860 RVA: 0x0001281E File Offset: 0x00010A1E
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(3)
			{
				TIUtilities.GetAttributeString(this.strIdx.ToEnum(CouncilorAttribute.None)),
				base.GetNumericComparisonString(false)
			};
		}
	}

	// Token: 0x0600035D RID: 861 RVA: 0x0001284C File Offset: 0x00010A4C
	public override bool PassesCondition(TIGameState state)
	{
		CouncilorAttribute councilorAttribute = this.strIdx.ToEnum(CouncilorAttribute.None);
		return state.ref_faction != null && councilorAttribute != CouncilorAttribute.None && TICondition.PassesComparison(this.sign, state.ref_faction.GetTotalStat(councilorAttribute, false, null), TIUtilities.GetIntValue(this.strValue));
	}
}
