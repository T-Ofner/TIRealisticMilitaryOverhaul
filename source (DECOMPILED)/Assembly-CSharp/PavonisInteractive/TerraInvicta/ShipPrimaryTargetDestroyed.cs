using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006B0 RID: 1712
	public class ShipPrimaryTargetDestroyed : GameEvent
	{
		// Token: 0x060028AF RID: 10415 RVA: 0x000D9C67 File Offset: 0x000D7E67
		public ShipPrimaryTargetDestroyed(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001EB1 RID: 7857
		public TISpaceShipState ship;
	}
}
