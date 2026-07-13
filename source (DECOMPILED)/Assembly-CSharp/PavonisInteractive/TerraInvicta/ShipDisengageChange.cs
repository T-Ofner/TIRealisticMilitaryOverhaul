using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006CF RID: 1743
	public class ShipDisengageChange : GameEvent
	{
		// Token: 0x060028CE RID: 10446 RVA: 0x000D9EE9 File Offset: 0x000D80E9
		public ShipDisengageChange(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001EE9 RID: 7913
		public TISpaceShipState ship;
	}
}
