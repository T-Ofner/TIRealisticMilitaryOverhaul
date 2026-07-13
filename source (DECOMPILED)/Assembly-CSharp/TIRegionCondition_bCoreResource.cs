using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000076 RID: 118
public class TIRegionCondition_bCoreResource : TIRegionCondition
{
	// Token: 0x060002B0 RID: 688 RVA: 0x000112A1 File Offset: 0x0000F4A1
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x060002B1 RID: 689 RVA: 0x000112A9 File Offset: 0x0000F4A9
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.miningRegionInlineSpritePath;
		}
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x000112B5 File Offset: 0x0000F4B5
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.resourceRegion, TIUtilities.GetBoolValue(this.strValue));
	}
}
