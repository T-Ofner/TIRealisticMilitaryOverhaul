using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000B6 RID: 182
public class TIFactionCondition_iSpaceDefenseFacilities : TIFactionCondition
{
	// Token: 0x1700006F RID: 111
	// (get) Token: 0x0600036D RID: 877 RVA: 0x00012AEB File Offset: 0x00010CEB
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}

	// Token: 0x0600036E RID: 878 RVA: 0x00012B00 File Offset: 0x00010D00
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, (from x in state.ref_faction.majorityControlNations.SelectMany<TINationState, TIRegionState>((TINationState x) => x.regions)
			where x.antiSpaceDefenses
			select x).Count<TIRegionState>(), TIUtilities.GetIntValue(this.strValue));
	}
}
