using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000F6 RID: 246
public class TIHabCondition_bHasMine : TIHabCondition
{
	// Token: 0x06000412 RID: 1042 RVA: 0x000142F7 File Offset: 0x000124F7
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && TICondition.PassesComparison(this.sign, state.ref_hab.HasMineFunctional, TIUtilities.GetBoolValue(this.strValue));
	}
}
