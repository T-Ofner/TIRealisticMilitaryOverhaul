using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006AE RID: 1710
	public class ShipRetreatsFromCombat : GameEvent
	{
		// Token: 0x060028AD RID: 10413 RVA: 0x000D9C42 File Offset: 0x000D7E42
		public ShipRetreatsFromCombat(TISpaceShipState ship)
		{
			this.shipState = ship;
		}

		// Token: 0x04001EAE RID: 7854
		public TISpaceShipState shipState;
	}
}
