using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000093 RID: 147
public class TIFactionCondition_efResourceIncomeMonthly : TIFactionCondition
{
	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060002FF RID: 767 RVA: 0x00011C6A File Offset: 0x0000FE6A
	public override string symbolResource
	{
		get
		{
			return TIUtilities.InlineResourceStr(this.strIdx.ToEnum(FactionResource.None));
		}
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x06000300 RID: 768 RVA: 0x00011C7D File Offset: 0x0000FE7D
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

	// Token: 0x06000301 RID: 769 RVA: 0x00011CA0 File Offset: 0x0000FEA0
	public override bool PassesCondition(TIGameState state)
	{
		FactionResource factionResource = this.strIdx.ToEnum(FactionResource.None);
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.GetMonthlyIncome(factionResource, false, false), TIUtilities.GetFloatValue(this.strValue));
	}
}
