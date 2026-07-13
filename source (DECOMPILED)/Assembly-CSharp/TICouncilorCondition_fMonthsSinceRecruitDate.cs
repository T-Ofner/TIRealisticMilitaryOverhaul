using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000EA RID: 234
public class TICouncilorCondition_fMonthsSinceRecruitDate : TIFactionCondition
{
	// Token: 0x17000083 RID: 131
	// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00013FF2 File Offset: 0x000121F2
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x060003F6 RID: 1014 RVA: 0x00014007 File Offset: 0x00012207
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, state.ref_councilor.MonthsSinceRecruitDate(), TIUtilities.GetFloatValue(this.strValue));
	}
}
