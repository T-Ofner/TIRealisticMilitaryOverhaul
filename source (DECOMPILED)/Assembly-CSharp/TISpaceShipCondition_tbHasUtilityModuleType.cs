using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000125 RID: 293
public class TISpaceShipCondition_tbHasUtilityModuleType : TISpaceShipCondition
{
	// Token: 0x0600047D RID: 1149 RVA: 0x000151C8 File Offset: 0x000133C8
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x0600047E RID: 1150 RVA: 0x000151D0 File Offset: 0x000133D0
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetTemplateValue<TIUtilityModuleTemplate>(this.strIdx).displayName };
		}
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x000151F0 File Offset: 0x000133F0
	public override bool PassesCondition(TIGameState state)
	{
		TIUtilityModuleTemplate templateValue = TIUtilities.GetTemplateValue<TIUtilityModuleTemplate>(this.strIdx);
		return state.ref_ship != null && TICondition.PassesComparison(this.sign, state.ref_ship.GetFunctionalUtilitySlotModuleTemplates(1f).Contains(templateValue), TIUtilities.GetBoolValue(this.strValue));
	}
}
