using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000D7 RID: 215
public class TICouncilorCondition_tbHomeNation : TICouncilorCondition
{
	// Token: 0x17000074 RID: 116
	// (get) Token: 0x060003BC RID: 956 RVA: 0x00013783 File Offset: 0x00011983
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetTemplateValue<TINationTemplate>(this.strIdx).displayName };
		}
	}

	// Token: 0x060003BD RID: 957 RVA: 0x000137A4 File Offset: 0x000119A4
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison(this.sign, state.ref_councilor.homeNation.template == TIUtilities.GetTemplateValue<TINationTemplate>(this.strIdx), TIUtilities.GetBoolValue(this.strValue));
	}
}
