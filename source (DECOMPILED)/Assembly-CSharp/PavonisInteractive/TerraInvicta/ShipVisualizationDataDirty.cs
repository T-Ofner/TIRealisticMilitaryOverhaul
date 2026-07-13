using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200063F RID: 1599
	public class ShipVisualizationDataDirty : GameEvent
	{
		// Token: 0x06002837 RID: 10295 RVA: 0x000D9440 File Offset: 0x000D7640
		public ShipVisualizationDataDirty(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001E2C RID: 7724
		public TISpaceShipState ship;
	}
}
