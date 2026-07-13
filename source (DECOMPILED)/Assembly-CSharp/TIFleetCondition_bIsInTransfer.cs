using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200011D RID: 285
public class TIFleetCondition_bIsInTransfer : TIFleetCondition
{
	// Token: 0x06000469 RID: 1129 RVA: 0x00014F9C File Offset: 0x0001319C
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_fleet != null && TICondition.PassesComparison(this.sign, state.ref_fleet.transferAssigned, TIUtilities.GetBoolValue(this.strValue));
	}
}
