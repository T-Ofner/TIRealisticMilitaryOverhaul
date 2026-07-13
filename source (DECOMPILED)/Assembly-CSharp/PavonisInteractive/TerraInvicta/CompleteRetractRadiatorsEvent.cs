using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200063E RID: 1598
	public class CompleteRetractRadiatorsEvent : GameEvent
	{
		// Token: 0x06002836 RID: 10294 RVA: 0x000D9431 File Offset: 0x000D7631
		public CompleteRetractRadiatorsEvent(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001E2B RID: 7723
		public TISpaceShipState ship;
	}
}
