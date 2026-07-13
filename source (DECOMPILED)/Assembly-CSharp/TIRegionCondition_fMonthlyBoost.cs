using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000078 RID: 120
public class TIRegionCondition_fMonthlyBoost : TIRegionCondition_Numeric_Symbol
{
	// Token: 0x17000048 RID: 72
	// (get) Token: 0x060002B8 RID: 696 RVA: 0x0001133F File Offset: 0x0000F53F
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.boostInlineSpritePath;
		}
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x0001134B File Offset: 0x0000F54B
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.boostPerMonth_dekatons, TIUtilities.GetFloatValue(this.strValue));
	}
}
