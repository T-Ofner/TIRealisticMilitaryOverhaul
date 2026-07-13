using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000074 RID: 116
public class TIRegionCondition_bCapital : TIRegionCondition
{
	// Token: 0x060002A8 RID: 680 RVA: 0x000111E6 File Offset: 0x0000F3E6
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x060002A9 RID: 681 RVA: 0x000111EE File Offset: 0x0000F3EE
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.capitalRegionInlineSpritePath;
		}
	}

	// Token: 0x060002AA RID: 682 RVA: 0x000111FC File Offset: 0x0000F3FC
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region == state.ref_region.nation.capital, TIUtilities.GetBoolValue(this.strValue));
	}
}
