using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000BB RID: 187
public class TIGlobalCondition_tbCompletedTech : TIGlobalCondition
{
	// Token: 0x17000073 RID: 115
	// (get) Token: 0x0600037B RID: 891 RVA: 0x00012D25 File Offset: 0x00010F25
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetTemplateValue<TITechTemplate>(this.strValue).displayName };
		}
	}

	// Token: 0x0600037C RID: 892 RVA: 0x00012D43 File Offset: 0x00010F43
	public override bool PassesCondition(TIGameState state = null)
	{
		return TICondition.PassesComparison<TITechTemplate>(this.sign, TIUtilities.GetTemplateValue<TITechTemplate>(this.strValue), TIGlobalResearchState.FinishedTechs());
	}
}
