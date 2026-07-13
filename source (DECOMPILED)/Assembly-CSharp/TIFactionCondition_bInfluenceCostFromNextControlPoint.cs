using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000A8 RID: 168
public class TIFactionCondition_bInfluenceCostFromNextControlPoint : TIFactionCondition
{
	// Token: 0x17000067 RID: 103
	// (get) Token: 0x06000344 RID: 836 RVA: 0x000125A1 File Offset: 0x000107A1
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x06000345 RID: 837 RVA: 0x000125B6 File Offset: 0x000107B6
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.GetAnnualControlPointMaintenanceCost() > 0f, TIUtilities.GetBoolValue(this.strValue));
	}
}
