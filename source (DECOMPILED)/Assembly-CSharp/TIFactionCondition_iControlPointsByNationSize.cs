using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000A7 RID: 167
public class TIFactionCondition_iControlPointsByNationSize : TIFactionCondition
{
	// Token: 0x17000066 RID: 102
	// (get) Token: 0x06000340 RID: 832 RVA: 0x000124EA File Offset: 0x000106EA
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				this.strIdx.ToString(),
				base.GetNumericComparisonString(false)
			};
		}
	}

	// Token: 0x06000341 RID: 833 RVA: 0x00012510 File Offset: 0x00010710
	public override bool PassesCondition(TIGameState state)
	{
		if (string.IsNullOrEmpty(this.strIdx))
		{
			this.strIdx = "0";
		}
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.controlPoints.Where<TIControlPoint>((TIControlPoint x) => x.nation.numControlPoints >= TIUtilities.GetIntValue(this.strIdx)).Count<TIControlPoint>(), TIUtilities.GetIntValue(this.strValue));
	}
}
