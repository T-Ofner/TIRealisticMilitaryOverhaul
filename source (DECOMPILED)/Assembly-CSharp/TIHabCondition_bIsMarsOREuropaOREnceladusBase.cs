using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200010F RID: 271
public class TIHabCondition_bIsMarsOREuropaOREnceladusBase : TIHabCondition
{
	// Token: 0x0600044A RID: 1098 RVA: 0x00014BBA File Offset: 0x00012DBA
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x00014BC4 File Offset: 0x00012DC4
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_hab != null && (TICondition.PassesComparison(this.sign, state.ref_hab.habSite.parentBody.displayName == "Mars", TIUtilities.GetBoolValue(this.strValue)) || TICondition.PassesComparison(this.sign, state.ref_hab.habSite.parentBody.displayName == "Europa", TIUtilities.GetBoolValue(this.strValue)) || TICondition.PassesComparison(this.sign, state.ref_hab.habSite.parentBody.displayName == "Enceladus", TIUtilities.GetBoolValue(this.strValue)));
	}
}
