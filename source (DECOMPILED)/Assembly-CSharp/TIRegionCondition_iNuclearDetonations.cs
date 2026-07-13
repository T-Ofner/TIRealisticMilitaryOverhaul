using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200007F RID: 127
public class TIRegionCondition_iNuclearDetonations : TIRegionCondition
{
	// Token: 0x1700004B RID: 75
	// (get) Token: 0x060002C9 RID: 713 RVA: 0x0001155B File Offset: 0x0000F75B
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.nukedRegionInlineSpritePath;
		}
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00011567 File Offset: 0x0000F767
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_region != null && TICondition.PassesComparison(this.sign, state.ref_region.nuclearDetonations, TIUtilities.GetIntValue(this.strValue));
	}
}
