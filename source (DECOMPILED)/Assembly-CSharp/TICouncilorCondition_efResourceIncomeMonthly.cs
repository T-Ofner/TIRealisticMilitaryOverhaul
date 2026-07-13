using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000E6 RID: 230
public class TICouncilorCondition_efResourceIncomeMonthly : TICouncilorCondition
{
	// Token: 0x1700007E RID: 126
	// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00013DEF File Offset: 0x00011FEF
	public override string symbolResource
	{
		get
		{
			return TIUtilities.InlineResourceStr(this.strIdx.ToEnum(FactionResource.None));
		}
	}

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00013E02 File Offset: 0x00012002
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

	// Token: 0x060003EA RID: 1002 RVA: 0x00013E24 File Offset: 0x00012024
	public override bool PassesCondition(TIGameState state)
	{
		FactionResource factionResource = this.strIdx.ToEnum(FactionResource.None);
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.GetMonthlyIncome(factionResource), TIUtilities.GetFloatValue(this.strValue));
	}
}
