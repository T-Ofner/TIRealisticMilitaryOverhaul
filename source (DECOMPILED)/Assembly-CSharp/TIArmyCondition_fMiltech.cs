using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200013C RID: 316
public class TIArmyCondition_fMiltech : TIArmyCondition_Numeric
{
	// Token: 0x17000094 RID: 148
	// (get) Token: 0x060004BB RID: 1211 RVA: 0x00015819 File Offset: 0x00013A19
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.miltechInlineSpritePath;
		}
	}

	// Token: 0x060004BC RID: 1212 RVA: 0x00015825 File Offset: 0x00013A25
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_army.techLevel, TIUtilities.GetFloatValue(this.strValue));
	}
}
