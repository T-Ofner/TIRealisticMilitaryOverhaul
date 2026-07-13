using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000D9 RID: 217
public class TICouncilorCondition_tbHasTrait : TICouncilorCondition
{
	// Token: 0x060003C1 RID: 961 RVA: 0x0001383C File Offset: 0x00011A3C
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithSign();
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x060003C2 RID: 962 RVA: 0x00013844 File Offset: 0x00011A44
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetTemplateValue<TITraitTemplate>(this.strIdx).displayName };
		}
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x00013862 File Offset: 0x00011A62
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && TICondition.PassesComparison<TITraitTemplate>(this.sign, TIUtilities.GetTemplateValue<TITraitTemplate>(this.strIdx), state.ref_councilor.traits);
	}
}
