using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000B9 RID: 185
public class TIFactionCondition_iAssassinations : TIFactionCondition
{
	// Token: 0x17000072 RID: 114
	// (get) Token: 0x06000376 RID: 886 RVA: 0x00012CAA File Offset: 0x00010EAA
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x06000377 RID: 887 RVA: 0x00012CC0 File Offset: 0x00010EC0
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, state.ref_faction.factionAssassinations.Sum<KeyValuePair<TIFactionState, int>>((KeyValuePair<TIFactionState, int> x) => x.Value), TIUtilities.GetIntValue(this.strValue));
	}
}
