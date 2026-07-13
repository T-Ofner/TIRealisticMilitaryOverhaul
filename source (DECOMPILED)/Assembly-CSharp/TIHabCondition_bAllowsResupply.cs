using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000102 RID: 258
public class TIHabCondition_bAllowsResupply : TIHabCondition
{
	// Token: 0x0600042A RID: 1066 RVA: 0x0001468B File Offset: 0x0001288B
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.AllowsResupply(state.ref_faction, true, true), TIUtilities.GetBoolValue(this.strValue));
	}
}
