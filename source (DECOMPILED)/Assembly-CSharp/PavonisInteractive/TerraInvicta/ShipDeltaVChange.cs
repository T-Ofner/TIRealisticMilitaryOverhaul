using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006CC RID: 1740
	public class ShipDeltaVChange : GameEvent
	{
		// Token: 0x060028CB RID: 10443 RVA: 0x000D9EBC File Offset: 0x000D80BC
		public ShipDeltaVChange(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001EE6 RID: 7910
		public TISpaceShipState ship;
	}
}
