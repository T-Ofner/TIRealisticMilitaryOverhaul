using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A7D RID: 2685
	public class SelectCombatStance : PlayerAction
	{
		// Token: 0x060064E2 RID: 25826 RVA: 0x002F0F20 File Offset: 0x002EF120
		public SelectCombatStance(TISpaceCombatState combat, TIFactionState faction, CombatStance stance)
		{
			this.combatID = combat.ID;
			this.factionID = faction.ID;
			this.stance = stance;
		}

		// Token: 0x060064E3 RID: 25827 RVA: 0x002F0F48 File Offset: 0x002EF148
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			TISpaceCombatState state2 = this.combatID.GetState<TISpaceCombatState>(false);
			TIPromptQueueState.RemovePromptStatic(state, null, state2, "PromptSelectSpaceCombatStance", 0);
			state2.stances[state] = this.stance;
			Debug.Log("Setting Combat Stance for " + state.displayName + ": " + this.stance.ToString());
			state2.SetRequiresBidding();
			state2.SetRequiresCombat();
			GameControl.eventManager.TriggerEvent(new CombatStanceSelected(state), null, Array.Empty<object>());
		}

		// Token: 0x040046FB RID: 18171
		private GameStateID combatID;

		// Token: 0x040046FC RID: 18172
		private GameStateID factionID;

		// Token: 0x040046FD RID: 18173
		private readonly CombatStance stance;
	}
}
