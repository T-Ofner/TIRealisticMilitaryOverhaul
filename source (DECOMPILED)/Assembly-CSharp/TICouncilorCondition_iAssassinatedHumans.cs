using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000E7 RID: 231
public class TICouncilorCondition_iAssassinatedHumans : TICouncilorCondition
{
	// Token: 0x17000080 RID: 128
	// (get) Token: 0x060003EC RID: 1004 RVA: 0x00013E78 File Offset: 0x00012078
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x060003ED RID: 1005 RVA: 0x00013E90 File Offset: 0x00012090
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, state.ref_councilor.assassinations.Where<KeyValuePair<TIFactionState, int>>((KeyValuePair<TIFactionState, int> x) => x.Key.IsActiveHumanFaction).Sum<KeyValuePair<TIFactionState, int>>((KeyValuePair<TIFactionState, int> x) => x.Value), TIUtilities.GetIntValue(this.strValue));
	}
}
