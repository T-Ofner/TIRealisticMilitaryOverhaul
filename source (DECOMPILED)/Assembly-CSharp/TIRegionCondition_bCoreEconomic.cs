using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000075 RID: 117
public class TIRegionCondition_bCoreEconomic : TIRegionCondition
{
	// Token: 0x060002AC RID: 684 RVA: 0x00011252 File Offset: 0x0000F452
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x060002AD RID: 685 RVA: 0x0001125A File Offset: 0x0000F45A
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.coreEconomicRegionInlineSpritePath;
		}
	}

	// Token: 0x060002AE RID: 686 RVA: 0x00011266 File Offset: 0x0000F466
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.coreEconomicRegion, TIUtilities.GetBoolValue(this.strValue));
	}
}
