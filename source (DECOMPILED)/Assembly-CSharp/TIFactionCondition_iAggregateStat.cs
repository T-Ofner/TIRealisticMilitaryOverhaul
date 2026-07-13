using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000AF RID: 175
public class TIFactionCondition_iAggregateStat : TIFactionCondition
{
	// Token: 0x17000069 RID: 105
	// (get) Token: 0x06000359 RID: 857 RVA: 0x00012797 File Offset: 0x00010997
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

	// Token: 0x0600035A RID: 858 RVA: 0x000127C4 File Offset: 0x000109C4
	public override bool PassesCondition(TIGameState state)
	{
		CouncilorAttribute councilorAttribute = this.strIdx.ToEnum(CouncilorAttribute.None);
		return state.ref_faction != null && councilorAttribute != CouncilorAttribute.None && TICondition.PassesComparison(this.sign, state.ref_faction.GetAggregateStat(councilorAttribute, false, null), (float)TIUtilities.GetIntValue(this.strValue));
	}
}
