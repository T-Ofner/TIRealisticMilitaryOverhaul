using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200063C RID: 1596
	public class InitiateRetractRadiatorsEvent : GameEvent
	{
		// Token: 0x06002834 RID: 10292 RVA: 0x000D9413 File Offset: 0x000D7613
		public InitiateRetractRadiatorsEvent(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001E29 RID: 7721
		public TISpaceShipState ship;
	}
}
