using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006BE RID: 1726
	public class ShipPropulsionValuesUpdated : GameEvent
	{
		// Token: 0x060028BD RID: 10429 RVA: 0x000D9D80 File Offset: 0x000D7F80
		public ShipPropulsionValuesUpdated(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001EC9 RID: 7881
		public TISpaceShipState ship;
	}
}
