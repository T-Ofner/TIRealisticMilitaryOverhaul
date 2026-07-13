using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000066 RID: 102
public class TINationCondition_fMiltechMaxDifferential : TINationCondition_Numeric_Symbol
{
	// Token: 0x1700003E RID: 62
	// (get) Token: 0x06000283 RID: 643 RVA: 0x00010E57 File Offset: 0x0000F057
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.miltechInlineSpritePath;
		}
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00010E63 File Offset: 0x0000F063
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.maxMilitaryTechLevel - state.ref_nation.militaryTechLevel, TIUtilities.GetFloatValue(this.strValue));
	}
}
