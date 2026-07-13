using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000FF RID: 255
public class TIHabCondition_fMarineCombatValue : TIHabCondition_Numeric
{
	// Token: 0x06000424 RID: 1060 RVA: 0x000145B6 File Offset: 0x000127B6
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.MarineModuleCombatValue(), TIUtilities.GetFloatValue(this.strValue));
	}
}
