using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200009A RID: 154
public class TIFactionCondition_iAtrocities : TIFactionCondition
{
	// Token: 0x1700005C RID: 92
	// (get) Token: 0x06000316 RID: 790 RVA: 0x00011F68 File Offset: 0x00010168
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x06000317 RID: 791 RVA: 0x00011F7D File Offset: 0x0001017D
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.atrocities, TIUtilities.GetIntValue(this.strValue));
	}
}
