using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200065F RID: 1631
	public class ShipSelectedEvent : GameEvent
	{
		// Token: 0x06002859 RID: 10329 RVA: 0x000D9656 File Offset: 0x000D7856
		public ShipSelectedEvent(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001E50 RID: 7760
		public TISpaceShipState ship;
	}
}
