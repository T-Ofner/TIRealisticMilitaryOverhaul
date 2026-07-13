using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200003D RID: 61
public class TINationCondition_bHasMilitary : TINationCondition
{
	// Token: 0x0600021A RID: 538 RVA: 0x00010085 File Offset: 0x0000E285
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_nation != null && TICondition.PassesComparison(this.sign, state.ref_nation.military, TIUtilities.GetBoolValue(this.strValue));
	}
}
