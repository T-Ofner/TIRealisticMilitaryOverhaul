using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000092 RID: 146
public class TIFactionCondition_efResourceIncomeDaily : TIFactionCondition
{
	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060002FB RID: 763 RVA: 0x00011BE0 File Offset: 0x0000FDE0
	public override string symbolResource
	{
		get
		{
			return TIUtilities.InlineResourceStr(this.strIdx.ToEnum(FactionResource.None));
		}
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060002FC RID: 764 RVA: 0x00011BF3 File Offset: 0x0000FDF3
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

	// Token: 0x060002FD RID: 765 RVA: 0x00011C14 File Offset: 0x0000FE14
	public override bool PassesCondition(TIGameState state)
	{
		FactionResource factionResource = this.strIdx.ToEnum(FactionResource.None);
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.GetDailyIncome(factionResource, false, false), TIUtilities.GetFloatValue(this.strValue));
	}
}
