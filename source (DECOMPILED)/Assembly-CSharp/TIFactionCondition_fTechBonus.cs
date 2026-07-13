using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000098 RID: 152
public class TIFactionCondition_fTechBonus : TIFactionCondition
{
	// Token: 0x1700005A RID: 90
	// (get) Token: 0x06000310 RID: 784 RVA: 0x00011E68 File Offset: 0x00010068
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

	// Token: 0x06000311 RID: 785 RVA: 0x00011E94 File Offset: 0x00010094
	public override bool PassesCondition(TIGameState state)
	{
		TechCategory techCategory = this.strIdx.ToEnum(TechCategory.Materials);
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.SumCategoryModifiers(techCategory), TIUtilities.GetFloatValue(this.strValue));
	}
}
