using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000E9 RID: 233
public class TICouncilorCondition_iAssassinations : TIFactionCondition
{
	// Token: 0x17000082 RID: 130
	// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00013F82 File Offset: 0x00012182
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x060003F3 RID: 1011 RVA: 0x00013F98 File Offset: 0x00012198
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, state.ref_councilor.assassinations.Sum<KeyValuePair<TIFactionState, int>>((KeyValuePair<TIFactionState, int> x) => x.Value), TIUtilities.GetIntValue(this.strValue));
	}
}
