using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000124 RID: 292
public class TISpaceShipCondition_iModulesWithSpecialRule : TISpaceShipCondition_Numeric
{
	// Token: 0x1700008F RID: 143
	// (get) Token: 0x0600047A RID: 1146 RVA: 0x00015152 File Offset: 0x00013352
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				this.strIdx,
				base.GetNumericComparisonString(false)
			};
		}
	}

	// Token: 0x0600047B RID: 1147 RVA: 0x00015174 File Offset: 0x00013374
	public override bool PassesCondition(TIGameState state)
	{
		SpecialModuleRule specialModuleRule = this.strIdx.ToEnum(SpecialModuleRule.None);
		return state.ref_ship != null && TICondition.PassesComparison(this.sign, state.ref_ship.SpecialModuleRuleCount(specialModuleRule), TIUtilities.GetIntValue(this.strValue));
	}
}
