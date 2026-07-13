using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000096 RID: 150
public class TIFactionCondition_fAvailableMissionControl : TIFactionCondition
{
	// Token: 0x17000058 RID: 88
	// (get) Token: 0x0600030A RID: 778 RVA: 0x00011DC6 File Offset: 0x0000FFC6
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x0600030B RID: 779 RVA: 0x00011DDB File Offset: 0x0000FFDB
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, (float)state.ref_faction.AvailableMissionControl, TIUtilities.GetFloatValue(this.strValue));
	}
}
