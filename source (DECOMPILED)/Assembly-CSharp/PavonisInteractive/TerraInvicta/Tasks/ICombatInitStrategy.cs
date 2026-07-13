using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000946 RID: 2374
	public interface ICombatInitStrategy
	{
		// Token: 0x06005A63 RID: 23139
		CombatStance SelectStance(TIFactionState faction, TISpaceCombatState combatState, Dictionary<TINationState, PlannedFighters> fighterPlan);

		// Token: 0x06005A64 RID: 23140
		float SelectBid_kps(TIFactionState faction, TISpaceCombatState combatState, out CombatStance extendedStance, out List<TISpaceShipState> chasers);
	}
}
