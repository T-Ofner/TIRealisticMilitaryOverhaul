using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000DD RID: 221
public class TICouncilorCondition_tbHasOrg : TICouncilorCondition
{
	// Token: 0x17000079 RID: 121
	// (get) Token: 0x060003D1 RID: 977 RVA: 0x00013AAD File Offset: 0x00011CAD
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetTemplateValue<TIOrgTemplate>(this.strIdx).displayName };
		}
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x00013ACB File Offset: 0x00011CCB
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.HasOrg(TIUtilities.GetTemplateValue<TIOrgTemplate>(this.strIdx)), TIUtilities.GetBoolValue(this.strValue));
	}
}
