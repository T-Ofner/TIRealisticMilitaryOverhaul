using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200010C RID: 268
public class TIHabCondition_efResourceIncomeAnnual : TIHabCondition_Numeric
{
	// Token: 0x17000088 RID: 136
	// (get) Token: 0x0600043F RID: 1087 RVA: 0x00014A09 File Offset: 0x00012C09
	public override string symbolResource
	{
		get
		{
			return TIUtilities.InlineResourceStr(this.strIdx.ToEnum(FactionResource.None));
		}
	}

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x06000440 RID: 1088 RVA: 0x00014A1C File Offset: 0x00012C1C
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

	// Token: 0x06000441 RID: 1089 RVA: 0x00014A40 File Offset: 0x00012C40
	public override bool PassesCondition(TIGameState state)
	{
		FactionResource factionResource = this.strIdx.ToEnum(FactionResource.None);
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.GetAnnualNetResourceIncome(state.ref_faction, factionResource), TIUtilities.GetFloatValue(this.strValue));
	}
}
