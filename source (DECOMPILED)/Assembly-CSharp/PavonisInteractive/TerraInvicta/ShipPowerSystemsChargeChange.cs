using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006CE RID: 1742
	public class ShipPowerSystemsChargeChange : GameEvent
	{
		// Token: 0x060028CD RID: 10445 RVA: 0x000D9EDA File Offset: 0x000D80DA
		public ShipPowerSystemsChargeChange(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001EE8 RID: 7912
		public TISpaceShipState ship;
	}
}
