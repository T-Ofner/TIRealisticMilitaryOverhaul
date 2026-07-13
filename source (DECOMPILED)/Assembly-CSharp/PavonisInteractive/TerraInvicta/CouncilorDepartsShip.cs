using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005F4 RID: 1524
	public class CouncilorDepartsShip : GameEvent
	{
		// Token: 0x060027EC RID: 10220 RVA: 0x000D8E3C File Offset: 0x000D703C
		public CouncilorDepartsShip(TICouncilorState councilor, TISpaceShipState ship)
		{
			this.councilor = councilor;
			this.ship = ship;
		}

		// Token: 0x04001DAF RID: 7599
		public TICouncilorState councilor;

		// Token: 0x04001DB0 RID: 7600
		public TISpaceShipState ship;
	}
}
