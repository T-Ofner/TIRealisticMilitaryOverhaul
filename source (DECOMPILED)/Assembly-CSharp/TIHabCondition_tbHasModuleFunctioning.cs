using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000F2 RID: 242
public class TIHabCondition_tbHasModuleFunctioning : TIHabCondition
{
	// Token: 0x06000406 RID: 1030 RVA: 0x00014187 File Offset: 0x00012387
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x06000407 RID: 1031 RVA: 0x0001418F File Offset: 0x0001238F
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetTemplateValue<TIHabModuleTemplate>(this.strIdx).displayName };
		}
	}

	// Token: 0x06000408 RID: 1032 RVA: 0x000141AD File Offset: 0x000123AD
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.ModuleFunctioning(TIUtilities.GetTemplateValue<TIHabModuleTemplate>(this.strIdx), false), TIUtilities.GetBoolValue(this.strValue));
	}
}
