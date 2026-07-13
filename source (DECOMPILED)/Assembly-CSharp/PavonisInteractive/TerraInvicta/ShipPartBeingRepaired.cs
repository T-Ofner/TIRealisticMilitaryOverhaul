using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006C3 RID: 1731
	public class ShipPartBeingRepaired : GameEvent
	{
		// Token: 0x060028C2 RID: 10434 RVA: 0x000D9DEE File Offset: 0x000D7FEE
		public ShipPartBeingRepaired(TISpaceShipState ship, ModuleDataEntry partData)
		{
			this.ship = ship;
			this.partData = partData;
		}

		// Token: 0x04001ED3 RID: 7891
		public TISpaceShipState ship;

		// Token: 0x04001ED4 RID: 7892
		public ModuleDataEntry partData;
	}
}
