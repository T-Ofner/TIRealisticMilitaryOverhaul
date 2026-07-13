using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A50 RID: 2640
	public class AddCombatManeuverAction : PlayerAction
	{
		// Token: 0x06006481 RID: 25729 RVA: 0x002EF42B File Offset: 0x002ED62B
		public AddCombatManeuverAction(TISpaceShipState ship, CombatManeuver maneuver)
		{
			this.shipID = ship.ID;
			this.maneuver = maneuver;
		}

		// Token: 0x06006482 RID: 25730 RVA: 0x002EF446 File Offset: 0x002ED646
		public override void Execute()
		{
			this.shipID.GetState<TISpaceShipState>(false).AddCombatManeuver(this.maneuver);
		}

		// Token: 0x0400468C RID: 18060
		private GameStateID shipID;

		// Token: 0x0400468D RID: 18061
		private CombatManeuver maneuver;
	}
}
