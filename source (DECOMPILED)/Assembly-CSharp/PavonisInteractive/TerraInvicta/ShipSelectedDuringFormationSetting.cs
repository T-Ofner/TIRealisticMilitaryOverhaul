using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006B4 RID: 1716
	public class ShipSelectedDuringFormationSetting : GameEvent
	{
		// Token: 0x060028B3 RID: 10419 RVA: 0x000D9CB1 File Offset: 0x000D7EB1
		public ShipSelectedDuringFormationSetting(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001EB7 RID: 7863
		public TISpaceShipState ship;
	}
}
