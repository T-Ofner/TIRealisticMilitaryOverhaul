using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000A3 RID: 163
public class TIFactionCondition_bCouncilorHasTraitOrPredecessor : TIFactionCondition
{
	// Token: 0x06000331 RID: 817 RVA: 0x0001226C File Offset: 0x0001046C
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x06000332 RID: 818 RVA: 0x00012274 File Offset: 0x00010474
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

	// Token: 0x06000333 RID: 819 RVA: 0x000122B4 File Offset: 0x000104B4
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.CouncilHasTrait(TIUtilities.GetTemplateValue<TITraitTemplate>(this.strIdx), false, null) || state.ref_faction.CouncilHasTrait(TIUtilities.GetTemplateValue<TITraitTemplate>(TIUtilities.GetTemplateValue<TITraitTemplate>(this.strIdx).upgradesFrom), false, null), TIUtilities.GetBoolValue(this.strValue));
	}
}
