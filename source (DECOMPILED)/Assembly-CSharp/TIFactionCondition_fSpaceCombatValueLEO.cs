using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000B5 RID: 181
public class TIFactionCondition_fSpaceCombatValueLEO : TIFactionCondition
{
	// Token: 0x1700006E RID: 110
	// (get) Token: 0x0600036A RID: 874 RVA: 0x00012A56 File Offset: 0x00010C56
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x0600036B RID: 875 RVA: 0x00012A6C File Offset: 0x00010C6C
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, state.ref_faction.fleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x.orbitState != null && x.orbitState.isEarthLEO).Sum<TISpaceFleetState>((TISpaceFleetState x) => x.SpaceCombatValue()), (float)TIUtilities.GetIntValue(this.strValue));
	}
}
