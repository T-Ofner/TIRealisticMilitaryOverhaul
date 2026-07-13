using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006C6 RID: 1734
	public class ShipSystemNoLongerBeingRepaired : GameEvent
	{
		// Token: 0x060028C5 RID: 10437 RVA: 0x000D9E30 File Offset: 0x000D8030
		public ShipSystemNoLongerBeingRepaired(TISpaceShipState ship, ShipSystem system)
		{
			this.ship = ship;
			this.system = system;
		}

		// Token: 0x04001ED9 RID: 7897
		public TISpaceShipState ship;

		// Token: 0x04001EDA RID: 7898
		public ShipSystem system;
	}
}
