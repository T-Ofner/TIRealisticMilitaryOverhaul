using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006C4 RID: 1732
	public class ShipPartNoLongerBeingRepaired : GameEvent
	{
		// Token: 0x060028C3 RID: 10435 RVA: 0x000D9E04 File Offset: 0x000D8004
		public ShipPartNoLongerBeingRepaired(TISpaceShipState ship, ModuleDataEntry partData)
		{
			this.ship = ship;
			this.partData = partData;
		}

		// Token: 0x04001ED5 RID: 7893
		public TISpaceShipState ship;

		// Token: 0x04001ED6 RID: 7894
		public ModuleDataEntry partData;
	}
}
