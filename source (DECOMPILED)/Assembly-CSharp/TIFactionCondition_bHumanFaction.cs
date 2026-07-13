using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000A1 RID: 161
public class TIFactionCondition_bHumanFaction : TIFactionCondition
{
	// Token: 0x0600032B RID: 811 RVA: 0x000121C3 File Offset: 0x000103C3
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.IsActiveHumanFaction, TIUtilities.GetBoolValue(this.strValue));
	}
}
