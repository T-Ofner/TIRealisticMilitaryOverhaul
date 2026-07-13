using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006CB RID: 1739
	public class ShipDestroyedByHeat : GameEvent
	{
		// Token: 0x060028CA RID: 10442 RVA: 0x000D9EAD File Offset: 0x000D80AD
		public ShipDestroyedByHeat(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001EE5 RID: 7909
		public TISpaceShipState ship;
	}
}
