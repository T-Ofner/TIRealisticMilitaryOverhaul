using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A57 RID: 2647
	public class SetCombatPrimaryTargetAction : PlayerAction
	{
		// Token: 0x0600648F RID: 25743 RVA: 0x002EF68C File Offset: 0x002ED88C
		public SetCombatPrimaryTargetAction(TISpaceShipState ship, CombatTargetableState target)
		{
			this.shipID = ship.ID;
			this.targetID = target.GetTargetableState().ID;
		}

		// Token: 0x06006490 RID: 25744 RVA: 0x002EF6B4 File Offset: 0x002ED8B4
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
			state.SetCombatPrimaryTarget(combatTargetableState);
			GameControl.spaceCombat.combatantLookup[state].ref_shipController.SetPrimaryTarget(GameControl.spaceCombat.combatantLookup[combatTargetableState]);
		}

		// Token: 0x04004697 RID: 18071
		private GameStateID shipID;

		// Token: 0x04004698 RID: 18072
		private GameStateID targetID;
	}
}
