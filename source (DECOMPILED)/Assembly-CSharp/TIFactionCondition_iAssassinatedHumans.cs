using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000B7 RID: 183
public class TIFactionCondition_iAssassinatedHumans : TIFactionCondition
{
	// Token: 0x17000070 RID: 112
	// (get) Token: 0x06000370 RID: 880 RVA: 0x00012B83 File Offset: 0x00010D83
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x06000371 RID: 881 RVA: 0x00012B98 File Offset: 0x00010D98
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, state.ref_faction.factionAssassinations.Where<KeyValuePair<TIFactionState, int>>((KeyValuePair<TIFactionState, int> x) => x.Key.IsActiveHumanFaction).Sum<KeyValuePair<TIFactionState, int>>((KeyValuePair<TIFactionState, int> x) => x.Value), TIUtilities.GetIntValue(this.strValue));
	}
}
