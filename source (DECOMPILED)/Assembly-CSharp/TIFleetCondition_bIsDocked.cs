using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200011C RID: 284
public class TIFleetCondition_bIsDocked : TIFleetCondition
{
	// Token: 0x06000467 RID: 1127 RVA: 0x00014F61 File Offset: 0x00013161
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_fleet != null && TICondition.PassesComparison(this.sign, state.ref_fleet.dockedOrLanded, TIUtilities.GetBoolValue(this.strValue));
	}
}
