using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000126 RID: 294
public class TISpaceShipCondition_tiNumberOfUtilityModulesType : TISpaceShipCondition_Numeric
{
	// Token: 0x17000091 RID: 145
	// (get) Token: 0x06000481 RID: 1153 RVA: 0x0001524D File Offset: 0x0001344D
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				TIUtilities.GetTemplateValue<TIUtilityModuleTemplate>(this.strIdx).displayName,
				base.GetNumericComparisonString(false)
			};
		}
	}

	// Token: 0x06000482 RID: 1154 RVA: 0x00015278 File Offset: 0x00013478
	public override bool PassesCondition(TIGameState state)
	{
		TIUtilityModuleTemplate template = TIUtilities.GetTemplateValue<TIUtilityModuleTemplate>(this.strIdx);
		return state.ref_ship != null && TICondition.PassesComparison(this.sign, state.ref_ship.GetFunctionalUtilitySlotModuleTemplates(1f).Count<TIUtilityModuleTemplate>((TIUtilityModuleTemplate x) => x == template), TIUtilities.GetIntValue(this.strValue));
	}
}
