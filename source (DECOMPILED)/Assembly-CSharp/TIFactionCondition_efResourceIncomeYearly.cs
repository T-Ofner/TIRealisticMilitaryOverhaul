using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000094 RID: 148
public class TIFactionCondition_efResourceIncomeYearly : TIFactionCondition
{
	// Token: 0x17000056 RID: 86
	// (get) Token: 0x06000303 RID: 771 RVA: 0x00011CF6 File Offset: 0x0000FEF6
	public override string symbolResource
	{
		get
		{
			return TIUtilities.InlineResourceStr(this.strIdx.ToEnum(FactionResource.None));
		}
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x06000304 RID: 772 RVA: 0x00011D09 File Offset: 0x0000FF09
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				this.symbolResource,
				base.GetNumericComparisonString(false)
			};
		}
	}

	// Token: 0x06000305 RID: 773 RVA: 0x00011D2C File Offset: 0x0000FF2C
	public override bool PassesCondition(TIGameState state)
	{
		FactionResource factionResource = this.strIdx.ToEnum(FactionResource.None);
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.GetYearlyIncome(factionResource, false, false, false), TIUtilities.GetFloatValue(this.strValue));
	}
}
