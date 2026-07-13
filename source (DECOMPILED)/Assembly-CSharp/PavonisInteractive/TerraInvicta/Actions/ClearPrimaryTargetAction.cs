using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A58 RID: 2648
	public class ClearPrimaryTargetAction : PlayerAction
	{
		// Token: 0x06006491 RID: 25745 RVA: 0x002EF767 File Offset: 0x002ED967
		public ClearPrimaryTargetAction(TISpaceShipState ship)
		{
			this.shipID = ship.ID;
		}

		// Token: 0x06006492 RID: 25746 RVA: 0x002EF77C File Offset: 0x002ED97C
		public override void Execute()
		{
			TISpaceShipState state = this.shipID.GetState<TISpaceShipState>(false);
			state.SetCombatPrimaryTarget(null);
			GameControl.spaceCombat.combatantLookup[state].ref_shipController.SetPrimaryTarget(null);
		}

		// Token: 0x04004699 RID: 18073
		private GameStateID shipID;
	}
}
