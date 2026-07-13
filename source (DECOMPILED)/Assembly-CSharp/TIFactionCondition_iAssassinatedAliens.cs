using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000B8 RID: 184
public class TIFactionCondition_iAssassinatedAliens : TIFactionCondition
{
	// Token: 0x17000071 RID: 113
	// (get) Token: 0x06000373 RID: 883 RVA: 0x00012C16 File Offset: 0x00010E16
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x06000374 RID: 884 RVA: 0x00012C2C File Offset: 0x00010E2C
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, state.ref_faction.factionAssassinations.Where<KeyValuePair<TIFactionState, int>>((KeyValuePair<TIFactionState, int> x) => x.Key.IsAlienFaction).Sum<KeyValuePair<TIFactionState, int>>((KeyValuePair<TIFactionState, int> x) => x.Value), TIUtilities.GetIntValue(this.strValue));
	}
}
