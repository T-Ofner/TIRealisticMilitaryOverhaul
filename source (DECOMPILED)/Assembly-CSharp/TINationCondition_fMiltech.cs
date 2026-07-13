using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200003C RID: 60
public class TINationCondition_fMiltech : TINationCondition_Numeric_Symbol
{
	// Token: 0x17000031 RID: 49
	// (get) Token: 0x06000217 RID: 535 RVA: 0x0001003E File Offset: 0x0000E23E
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.miltechInlineSpritePath;
		}
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0001004A File Offset: 0x0000E24A
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.militaryTechLevel, TIUtilities.GetFloatValue(this.strValue));
	}
}
