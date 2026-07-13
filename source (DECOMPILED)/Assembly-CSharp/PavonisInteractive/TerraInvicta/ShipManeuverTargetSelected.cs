using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006B1 RID: 1713
	public class ShipManeuverTargetSelected : GameEvent
	{
		// Token: 0x060028B0 RID: 10416 RVA: 0x000D9C76 File Offset: 0x000D7E76
		public ShipManeuverTargetSelected(TISpaceShipState ship, CombatTargetableState target)
		{
			this.ship = ship;
			this.target = target;
		}

		// Token: 0x04001EB2 RID: 7858
		public TISpaceShipState ship;

		// Token: 0x04001EB3 RID: 7859
		public CombatTargetableState target;
	}
}
