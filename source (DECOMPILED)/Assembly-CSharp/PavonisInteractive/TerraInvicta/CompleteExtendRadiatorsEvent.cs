using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200063D RID: 1597
	public class CompleteExtendRadiatorsEvent : GameEvent
	{
		// Token: 0x06002835 RID: 10293 RVA: 0x000D9422 File Offset: 0x000D7622
		public CompleteExtendRadiatorsEvent(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001E2A RID: 7722
		public TISpaceShipState ship;
	}
}
