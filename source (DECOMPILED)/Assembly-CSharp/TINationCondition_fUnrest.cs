using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200003E RID: 62
public class TINationCondition_fUnrest : TINationCondition_Numeric_Symbol
{
	// Token: 0x17000032 RID: 50
	// (get) Token: 0x0600021C RID: 540 RVA: 0x000100C0 File Offset: 0x0000E2C0
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.unrestInlineSpritePath;
		}
	}

	// Token: 0x0600021D RID: 541 RVA: 0x000100CC File Offset: 0x0000E2CC
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.unrest, TIUtilities.GetFloatValue(this.strValue));
	}
}
