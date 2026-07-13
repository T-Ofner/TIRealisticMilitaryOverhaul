using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000140 RID: 320
public class TIArmyCondition_fNationMiltechDifferential : TIArmyCondition_Numeric
{
	// Token: 0x17000096 RID: 150
	// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0001596E File Offset: 0x00013B6E
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.miltechInlineSpritePath;
		}
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x0001597C File Offset: 0x00013B7C
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_army != null && state.ref_nation != null && TICondition.PassesComparison(this.sign, Mathf.Abs(state.ref_army.techLevel - state.ref_nation.militaryTechLevel), TIUtilities.GetFloatValue(this.strValue));
	}
}
