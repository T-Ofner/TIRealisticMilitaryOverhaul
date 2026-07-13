using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006D2 RID: 1746
	public class ShipCommandExecuted : GameEvent
	{
		// Token: 0x060028D1 RID: 10449 RVA: 0x000D9F43 File Offset: 0x000D8143
		public ShipCommandExecuted(TISpaceShipState ship, TIShipCommandTemplate command)
		{
			this.ship = ship;
			this.command = command;
		}

		// Token: 0x04001EF2 RID: 7922
		public TISpaceShipState ship;

		// Token: 0x04001EF3 RID: 7923
		public TIShipCommandTemplate command;
	}
}
