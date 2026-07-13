using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A56 RID: 2646
	public class ClearManeuverTargetAction : PlayerAction
	{
		// Token: 0x0600648D RID: 25741 RVA: 0x002EF63B File Offset: 0x002ED83B
		public ClearManeuverTargetAction(TISpaceShipState ship)
		{
			this.shipID = ship.ID;
		}

		// Token: 0x0600648E RID: 25742 RVA: 0x002EF650 File Offset: 0x002ED850
		public override void Execute()
		{
			TISpaceShipState state = this.shipID.GetState<TISpaceShipState>(false);
			state.SetCombatManeuverTarget(null);
			GameControl.spaceCombat.combatantLookup[state].ref_shipController.SetManeuverTarget(null);
		}

		// Token: 0x04004696 RID: 18070
		private GameStateID shipID;
	}
}
