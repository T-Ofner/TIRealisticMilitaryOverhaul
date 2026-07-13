using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A55 RID: 2645
	public class SetManeuverPrimaryTargetAction : PlayerAction
	{
		// Token: 0x0600648B RID: 25739 RVA: 0x002EF560 File Offset: 0x002ED760
		public SetManeuverPrimaryTargetAction(TISpaceShipState ship, CombatTargetableState target)
		{
			this.shipID = ship.ID;
			this.targetID = target.GetTargetableState().ID;
		}

		// Token: 0x0600648C RID: 25740 RVA: 0x002EF588 File Offset: 0x002ED788
		public override void Execute()
		{
			TISpaceShipState state = this.shipID.GetState<TISpaceShipState>(false);
			CombatTargetableState combatTargetableState = this.targetID.GetState<TIGameState>(true) as CombatTargetableState;
			if (!GameControl.spaceCombat.combatantLookup.ContainsKey(state))
			{
				Debug.LogError("Combat Lookup Is Missing the ship attempting to target: " + ((state != null) ? state.displayName : null));
				return;
			}
			if (!GameControl.spaceCombat.combatantLookup.ContainsKey(combatTargetableState))
			{
				Debug.LogError("Combat Lookup Is Missing the target ship" + state.displayName);
				return;
			}
			state.SetCombatManeuverTarget(combatTargetableState);
			GameControl.spaceCombat.combatantLookup[state].ref_shipController.SetManeuverTarget(GameControl.spaceCombat.combatantLookup[combatTargetableState]);
		}

		// Token: 0x04004694 RID: 18068
		private GameStateID shipID;

		// Token: 0x04004695 RID: 18069
		private GameStateID targetID;
	}
}
