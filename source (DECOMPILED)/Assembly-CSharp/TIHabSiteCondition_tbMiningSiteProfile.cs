using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000115 RID: 277
public class TIHabSiteCondition_tbMiningSiteProfile : TIHabSiteCondition
{
	// Token: 0x06000457 RID: 1111 RVA: 0x00014D62 File Offset: 0x00012F62
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x06000458 RID: 1112 RVA: 0x00014D6A File Offset: 0x00012F6A
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetTemplateValue<TIMiningProfileTemplate>(this.strIdx).displayName };
		}
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x00014D88 File Offset: 0x00012F88
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_habSite.miningProfile == TIUtilities.GetTemplateValue<TIMiningProfileTemplate>(this.strIdx), TIUtilities.GetBoolValue(this.strValue));
	}
}
