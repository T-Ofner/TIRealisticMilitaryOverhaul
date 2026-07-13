using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000099 RID: 153
public class TIFactionCondition_fTechBonusFromFleets : TIFactionCondition
{
	// Token: 0x1700005B RID: 91
	// (get) Token: 0x06000313 RID: 787 RVA: 0x00011EE8 File Offset: 0x000100E8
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

	// Token: 0x06000314 RID: 788 RVA: 0x00011F14 File Offset: 0x00010114
	public override bool PassesCondition(TIGameState state)
	{
		TechCategory techCategory = this.strIdx.ToEnum(TechCategory.Materials);
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.FleetsModifier(techCategory), TIUtilities.GetFloatValue(this.strValue));
	}
}
