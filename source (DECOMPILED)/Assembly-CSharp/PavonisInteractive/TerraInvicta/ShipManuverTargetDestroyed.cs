using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006B2 RID: 1714
	public class ShipManuverTargetDestroyed : GameEvent
	{
		// Token: 0x060028B1 RID: 10417 RVA: 0x000D9C8C File Offset: 0x000D7E8C
		public ShipManuverTargetDestroyed(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001EB4 RID: 7860
		public TISpaceShipState ship;
	}
}
