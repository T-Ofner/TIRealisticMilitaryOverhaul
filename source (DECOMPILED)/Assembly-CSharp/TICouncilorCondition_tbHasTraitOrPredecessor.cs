using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000DA RID: 218
public class TICouncilorCondition_tbHasTraitOrPredecessor : TICouncilorCondition
{
	// Token: 0x060003C5 RID: 965 RVA: 0x0001389D File Offset: 0x00011A9D
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithSign();
	}

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x060003C6 RID: 966 RVA: 0x000138A5 File Offset: 0x00011AA5
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				TIUtilities.GetTemplateValue<TITraitTemplate>(TIUtilities.GetTemplateValue<TITraitTemplate>(this.strIdx).upgradesFrom).displayName,
				TIUtilities.GetTemplateValue<TITraitTemplate>(this.strIdx).displayName
			};
		}
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x000138E4 File Offset: 0x00011AE4
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_councilor != null && (TICondition.PassesComparison<TITraitTemplate>(this.sign, TIUtilities.GetTemplateValue<TITraitTemplate>(this.strIdx), state.ref_councilor.traits) || TICondition.PassesComparison<TITraitTemplate>(this.sign, TIUtilities.GetTemplateValue<TITraitTemplate>(TIUtilities.GetTemplateValue<TITraitTemplate>(this.strIdx).upgradesFrom), state.ref_councilor.traits));
	}
}
