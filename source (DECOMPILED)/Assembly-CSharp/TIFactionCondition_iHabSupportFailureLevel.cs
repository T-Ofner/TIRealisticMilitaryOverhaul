using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000B2 RID: 178
public class TIFactionCondition_iHabSupportFailureLevel : TIFactionCondition
{
	// Token: 0x1700006B RID: 107
	// (get) Token: 0x06000361 RID: 865 RVA: 0x00012918 File Offset: 0x00010B18
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x06000362 RID: 866 RVA: 0x00012930 File Offset: 0x00010B30
	public override bool PassesCondition(TIGameState state)
	{
		int num = 0;
		if (state.ref_faction != null)
		{
			if (state.ref_faction.InsufficientBoostToSupportHabs())
			{
				num++;
			}
			if (state.ref_faction.Insolvent)
			{
				num++;
			}
			if (state.ref_faction.MissionControlShortage > 0)
			{
				num++;
			}
		}
		return TICondition.PassesComparison(this.sign, num, TIUtilities.GetIntValue(this.strValue));
	}
}
