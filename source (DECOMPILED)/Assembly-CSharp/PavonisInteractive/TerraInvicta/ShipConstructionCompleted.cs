using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200062F RID: 1583
	public class ShipConstructionCompleted : GameEvent
	{
		// Token: 0x06002827 RID: 10279 RVA: 0x000D92A2 File Offset: 0x000D74A2
		public ShipConstructionCompleted(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001E07 RID: 7687
		public TISpaceShipState ship;
	}
}
