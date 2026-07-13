using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000042 RID: 66
public class TINationCondition_fPerCapitaGDPFractionOfHighest : TINationCondition_Numeric_Symbol
{
	// Token: 0x17000036 RID: 54
	// (get) Token: 0x06000228 RID: 552 RVA: 0x00010242 File Offset: 0x0000E442
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.perCapitaGDPInlineSpritePath;
		}
	}

	// Token: 0x06000229 RID: 553 RVA: 0x0001024E File Offset: 0x0000E44E
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.PerCapitaGDPFractionOfHighest(TIUtilities.GetIntValue(this.strIdx)), TIUtilities.GetFloatValue(this.strValue));
	}
}
