using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000AE RID: 174
public class TIFactionCondition_iAlienInvestigations : TIFactionCondition
{
	// Token: 0x17000068 RID: 104
	// (get) Token: 0x06000356 RID: 854 RVA: 0x00012747 File Offset: 0x00010947
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x06000357 RID: 855 RVA: 0x0001275C File Offset: 0x0001095C
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.alienInvestigations, TIUtilities.GetIntValue(this.strValue));
	}
}
