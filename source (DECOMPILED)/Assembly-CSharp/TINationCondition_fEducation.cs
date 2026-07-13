using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200003A RID: 58
public class TINationCondition_fEducation : TINationCondition_Numeric_Symbol
{
	// Token: 0x1700002F RID: 47
	// (get) Token: 0x06000211 RID: 529 RVA: 0x0000FFB0 File Offset: 0x0000E1B0
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.educationInlineSpritePath;
		}
	}

	// Token: 0x06000212 RID: 530 RVA: 0x0000FFBC File Offset: 0x0000E1BC
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.education, TIUtilities.GetFloatValue(this.strValue));
	}
}
