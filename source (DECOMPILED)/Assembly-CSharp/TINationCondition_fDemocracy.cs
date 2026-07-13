using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000039 RID: 57
public class TINationCondition_fDemocracy : TINationCondition_Numeric_Symbol
{
	// Token: 0x1700002E RID: 46
	// (get) Token: 0x0600020E RID: 526 RVA: 0x0000FF69 File Offset: 0x0000E169
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.democracyInlineSpritePath;
		}
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0000FF75 File Offset: 0x0000E175
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.democracy, TIUtilities.GetFloatValue(this.strValue));
	}
}
