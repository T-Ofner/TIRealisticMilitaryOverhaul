using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000B4 RID: 180
public class TIFactionCondition_iMines : TIFactionCondition
{
	// Token: 0x1700006D RID: 109
	// (get) Token: 0x06000367 RID: 871 RVA: 0x000129E5 File Offset: 0x00010BE5
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x06000368 RID: 872 RVA: 0x000129FC File Offset: 0x00010BFC
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, state.ref_faction.habs.Count<TIHabState>((TIHabState x) => x.HasMineFunctional), TIUtilities.GetIntValue(this.strValue));
	}
}
