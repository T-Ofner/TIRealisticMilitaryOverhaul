using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000097 RID: 151
public class TIFactionCondition_fMissionControlBalance : TIFactionCondition
{
	// Token: 0x17000059 RID: 89
	// (get) Token: 0x0600030D RID: 781 RVA: 0x00011E17 File Offset: 0x00010017
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x0600030E RID: 782 RVA: 0x00011E2C File Offset: 0x0001002C
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, (float)state.ref_faction.MissionControlBalance, TIUtilities.GetFloatValue(this.strValue));
	}
}
