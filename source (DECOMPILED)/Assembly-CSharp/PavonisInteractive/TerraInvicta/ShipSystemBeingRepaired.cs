using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006C5 RID: 1733
	public class ShipSystemBeingRepaired : GameEvent
	{
		// Token: 0x060028C4 RID: 10436 RVA: 0x000D9E1A File Offset: 0x000D801A
		public ShipSystemBeingRepaired(TISpaceShipState ship, ShipSystem system)
		{
			this.ship = ship;
			this.system = system;
		}

		// Token: 0x04001ED7 RID: 7895
		public TISpaceShipState ship;

		// Token: 0x04001ED8 RID: 7896
		public ShipSystem system;
	}
}
