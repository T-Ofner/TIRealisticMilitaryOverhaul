using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200007A RID: 122
public class TIRegionCondition_fPerCapitaGDP : TIRegionCondition_Numeric_Symbol
{
	// Token: 0x1700004A RID: 74
	// (get) Token: 0x060002BE RID: 702 RVA: 0x000113CD File Offset: 0x0000F5CD
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.perCapitaGDPInlineSpritePath;
		}
	}

	// Token: 0x060002BF RID: 703 RVA: 0x000113D9 File Offset: 0x0000F5D9
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.regionalPerCapitaGDP, (double)TIUtilities.GetFloatValue(this.strValue));
	}
}
