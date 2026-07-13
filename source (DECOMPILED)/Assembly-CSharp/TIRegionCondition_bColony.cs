using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000077 RID: 119
public class TIRegionCondition_bColony : TIRegionCondition
{
	// Token: 0x060002B4 RID: 692 RVA: 0x000112F0 File Offset: 0x0000F4F0
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x060002B5 RID: 693 RVA: 0x000112F8 File Offset: 0x0000F4F8
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.colonyRegionInlineSpritePath;
		}
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x00011304 File Offset: 0x0000F504
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.colonyRegion, TIUtilities.GetBoolValue(this.strValue));
	}
}
