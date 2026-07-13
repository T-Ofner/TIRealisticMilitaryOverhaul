using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000106 RID: 262
public class TIHabCondition_iCompletedModules : TIHabCondition_Numeric
{
	// Token: 0x06000432 RID: 1074 RVA: 0x00014784 File Offset: 0x00012984
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.CompletedModules().Count<TIHabModuleState>(), TIUtilities.GetIntValue(this.strValue));
	}
}
