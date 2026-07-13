using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200063B RID: 1595
	public class InitiateExtendRadiatorsEvent : GameEvent
	{
		// Token: 0x06002833 RID: 10291 RVA: 0x000D9404 File Offset: 0x000D7604
		public InitiateExtendRadiatorsEvent(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001E28 RID: 7720
		public TISpaceShipState ship;
	}
}
