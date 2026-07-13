using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000107 RID: 263
public class TIHabCondition_fTechBonus : TIHabCondition_Numeric
{
	// Token: 0x17000087 RID: 135
	// (get) Token: 0x06000434 RID: 1076 RVA: 0x000147C4 File Offset: 0x000129C4
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				TIGenericTechTemplate.GetTechCategoryString(this.strIdx.ToEnum(TechCategory.Materials)),
				base.GetNumericComparisonString(false)
			};
		}
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x000147F0 File Offset: 0x000129F0
	public override bool PassesCondition(TIGameState state)
	{
		TechCategory techCategory = this.strIdx.ToEnum(TechCategory.Materials);
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.GetNetTechBonusByFaction(techCategory, state.ref_faction, false), TIUtilities.GetFloatValue(this.strValue));
	}
}
