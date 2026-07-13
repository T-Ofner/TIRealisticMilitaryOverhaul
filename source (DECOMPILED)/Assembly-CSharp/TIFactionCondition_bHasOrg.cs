using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000A5 RID: 165
public class TIFactionCondition_bHasOrg : TIFactionCondition
{
	// Token: 0x17000064 RID: 100
	// (get) Token: 0x0600033A RID: 826 RVA: 0x000123FD File Offset: 0x000105FD
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetTemplateValue<TIOrgTemplate>(this.strIdx).displayName };
		}
	}

	// Token: 0x0600033B RID: 827 RVA: 0x0001241B File Offset: 0x0001061B
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.CouncilHasOrg(TIUtilities.GetTemplateValue<TIOrgTemplate>(this.strIdx), false), TIUtilities.GetBoolValue(this.strValue));
	}
}
