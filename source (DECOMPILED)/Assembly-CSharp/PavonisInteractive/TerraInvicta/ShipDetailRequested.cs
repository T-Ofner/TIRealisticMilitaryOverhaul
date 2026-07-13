using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005CE RID: 1486
	public class ShipDetailRequested : GameEvent
	{
		// Token: 0x060027C6 RID: 10182 RVA: 0x000D8BC9 File Offset: 0x000D6DC9
		public ShipDetailRequested(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001D81 RID: 7553
		public TISpaceShipState ship;
	}
}
