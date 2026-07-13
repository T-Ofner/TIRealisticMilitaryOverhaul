using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000038 RID: 56
public class TINationCondition_fCohesion : TINationCondition_Numeric_Symbol
{
	// Token: 0x1700002D RID: 45
	// (get) Token: 0x0600020B RID: 523 RVA: 0x0000FF22 File Offset: 0x0000E122
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.cohesionInlineSpritePath;
		}
	}

	// Token: 0x0600020C RID: 524 RVA: 0x0000FF2E File Offset: 0x0000E12E
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.cohesion, TIUtilities.GetFloatValue(this.strValue));
	}
}
