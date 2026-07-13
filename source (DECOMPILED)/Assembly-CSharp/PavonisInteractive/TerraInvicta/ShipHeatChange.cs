using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006CD RID: 1741
	public class ShipHeatChange : GameEvent
	{
		// Token: 0x060028CC RID: 10444 RVA: 0x000D9ECB File Offset: 0x000D80CB
		public ShipHeatChange(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001EE7 RID: 7911
		public TISpaceShipState ship;
	}
}
