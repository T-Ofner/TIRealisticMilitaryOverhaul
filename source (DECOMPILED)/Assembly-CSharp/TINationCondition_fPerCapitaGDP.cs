using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200003F RID: 63
public class TINationCondition_fPerCapitaGDP : TINationCondition_Numeric_Symbol
{
	// Token: 0x17000033 RID: 51
	// (get) Token: 0x0600021F RID: 543 RVA: 0x00010107 File Offset: 0x0000E307
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.perCapitaGDPInlineSpritePath;
		}
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00010113 File Offset: 0x0000E313
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.perCapitaGDP, TIUtilities.GetFloatValue(this.strValue));
	}
}
