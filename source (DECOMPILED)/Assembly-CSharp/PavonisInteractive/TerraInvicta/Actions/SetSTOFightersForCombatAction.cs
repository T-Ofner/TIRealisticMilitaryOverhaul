using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A91 RID: 2705
	public class SetSTOFightersForCombatAction : PlayerAction
	{
		// Token: 0x0600650B RID: 25867 RVA: 0x002F19A0 File Offset: 0x002EFBA0
		public SetSTOFightersForCombatAction(TISpaceCombatState combat, TIFactionState faction, Dictionary<TINationState, PlannedFighters> fighterPlan)
		{
			this.combatID = combat.ID;
			this.factionID = faction.ID;
			this.fighterPlan = fighterPlan;
		}

		// Token: 0x0600650C RID: 25868 RVA: 0x002F19C8 File Offset: 0x002EFBC8
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			this.combatID.GetState<TISpaceCombatState>(false).AddFightersToCombat(state, this.fighterPlan);
		}

		// Token: 0x0400473C RID: 18236
		private GameStateID factionID;

		// Token: 0x0400473D RID: 18237
		private GameStateID combatID;

		// Token: 0x0400473E RID: 18238
		private readonly Dictionary<TINationState, PlannedFighters> fighterPlan;
	}
}
