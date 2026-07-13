using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000123 RID: 291
public class TISpaceShipCondition_bHasSpecialRule : TISpaceShipCondition
{
	// Token: 0x06000476 RID: 1142 RVA: 0x000150DB File Offset: 0x000132DB
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x06000477 RID: 1143 RVA: 0x000150E3 File Offset: 0x000132E3
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { this.strIdx };
		}
	}

	// Token: 0x06000478 RID: 1144 RVA: 0x000150F8 File Offset: 0x000132F8
	public override bool PassesCondition(TIGameState state)
	{
		SpecialModuleRule specialModuleRule = this.strIdx.ToEnum(SpecialModuleRule.None);
		return state.ref_ship != null && TICondition.PassesComparison(this.sign, state.ref_ship.SpecialModuleRules(false).Contains(specialModuleRule), TIUtilities.GetBoolValue(this.strValue));
	}
}
