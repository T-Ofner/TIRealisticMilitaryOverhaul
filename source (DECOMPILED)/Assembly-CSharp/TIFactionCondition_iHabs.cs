using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000B3 RID: 179
public class TIFactionCondition_iHabs : TIFactionCondition
{
	// Token: 0x1700006C RID: 108
	// (get) Token: 0x06000364 RID: 868 RVA: 0x000129A0 File Offset: 0x00010BA0
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x06000365 RID: 869 RVA: 0x000129B5 File Offset: 0x00010BB5
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, state.ref_faction.habs.Count, TIUtilities.GetIntValue(this.strValue));
	}
}
