using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000105 RID: 261
public class TIHabCondition_iOkayModules : TIHabCondition_Numeric
{
	// Token: 0x06000430 RID: 1072 RVA: 0x00014744 File Offset: 0x00012944
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.OkayModules().Count<TIHabModuleState>(), TIUtilities.GetIntValue(this.strValue));
	}
}
