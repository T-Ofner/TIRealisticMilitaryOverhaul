using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000F3 RID: 243
public class TIHabCondition_tbHasModuleOrUpgradePrereqFunctioning : TIHabCondition
{
	// Token: 0x0600040A RID: 1034 RVA: 0x000141F4 File Offset: 0x000123F4
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x0600040B RID: 1035 RVA: 0x000141FC File Offset: 0x000123FC
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				TIUtilities.GetTemplateValue<TIHabModuleTemplate>(TIUtilities.GetTemplateValue<TIHabModuleTemplate>(this.strIdx).upgradesFromName).displayName,
				TIUtilities.GetTemplateValue<TIHabModuleTemplate>(this.strIdx).displayName
			};
		}
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x0001423A File Offset: 0x0001243A
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.ModuleFunctioning(TIUtilities.GetTemplateValue<TIHabModuleTemplate>(this.strIdx), true), TIUtilities.GetBoolValue(this.strValue));
	}
}
