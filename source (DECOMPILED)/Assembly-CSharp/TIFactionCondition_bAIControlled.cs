using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200008C RID: 140
public class TIFactionCondition_bAIControlled : TIFactionCondition
{
	// Token: 0x060002E5 RID: 741 RVA: 0x0001191F File Offset: 0x0000FB1F
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, state.ref_faction.player.isAI, TIUtilities.GetBoolValue(this.strValue));
	}
}
