using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A51 RID: 2641
	public class CancelCombatManeuverAction : PlayerAction
	{
		// Token: 0x06006483 RID: 25731 RVA: 0x002EF45F File Offset: 0x002ED65F
		public CancelCombatManeuverAction(TISpaceShipState ship, CombatManeuver maneuver)
		{
			this.shipID = ship.ID;
			this.maneuver = maneuver;
		}

		// Token: 0x06006484 RID: 25732 RVA: 0x002EF47A File Offset: 0x002ED67A
		public override void Execute()
		{
			this.shipID.GetState<TISpaceShipState>(false).RemoveCombatManeuver(this.maneuver);
		}

		// Token: 0x0400468E RID: 18062
		private GameStateID shipID;

		// Token: 0x0400468F RID: 18063
		private CombatManeuver maneuver;
	}
}
