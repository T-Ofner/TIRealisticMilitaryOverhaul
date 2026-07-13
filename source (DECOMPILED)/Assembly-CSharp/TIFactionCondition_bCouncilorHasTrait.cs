using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000A2 RID: 162
public class TIFactionCondition_bCouncilorHasTrait : TIFactionCondition
{
	// Token: 0x0600032D RID: 813 RVA: 0x000121FE File Offset: 0x000103FE
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x0600032E RID: 814 RVA: 0x00012206 File Offset: 0x00010406
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetTemplateValue<TITraitTemplate>(this.strIdx).displayName };
		}
	}

	// Token: 0x0600032F RID: 815 RVA: 0x00012224 File Offset: 0x00010424
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.CouncilHasTrait(TIUtilities.GetTemplateValue<TITraitTemplate>(this.strIdx), false, null), TIUtilities.GetBoolValue(this.strValue));
	}
}
