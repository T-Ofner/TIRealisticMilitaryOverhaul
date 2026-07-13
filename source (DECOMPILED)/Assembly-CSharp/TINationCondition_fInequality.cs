using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200003B RID: 59
public class TINationCondition_fInequality : TINationCondition_Numeric_Symbol
{
	// Token: 0x17000030 RID: 48
	// (get) Token: 0x06000214 RID: 532 RVA: 0x0000FFF7 File Offset: 0x0000E1F7
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.inequalityInlineSpritePath;
		}
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00010003 File Offset: 0x0000E203
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.inequality, TIUtilities.GetFloatValue(this.strValue));
	}
}
