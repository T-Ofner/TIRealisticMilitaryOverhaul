using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000043 RID: 67
public class TINationCondition_fPerCapitaGDPFractionOfLowest : TINationCondition_Numeric_Symbol
{
	// Token: 0x17000037 RID: 55
	// (get) Token: 0x0600022B RID: 555 RVA: 0x00010294 File Offset: 0x0000E494
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.perCapitaGDPInlineSpritePath;
		}
	}

	// Token: 0x0600022C RID: 556 RVA: 0x000102A0 File Offset: 0x0000E4A0
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.PerCapitaGDPFractionOfLowest(TIUtilities.GetIntValue(this.strIdx)), TIUtilities.GetFloatValue(this.strValue));
	}
}
