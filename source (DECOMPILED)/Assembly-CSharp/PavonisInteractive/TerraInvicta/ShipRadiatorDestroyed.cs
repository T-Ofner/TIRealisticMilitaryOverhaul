using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006C9 RID: 1737
	public class ShipRadiatorDestroyed : GameEvent
	{
		// Token: 0x060028C8 RID: 10440 RVA: 0x000D9E72 File Offset: 0x000D8072
		public ShipRadiatorDestroyed(TISpaceShipState ship, ModuleDataEntry radiatorModule)
		{
			this.ship = ship;
			this.radiatorModule = radiatorModule;
		}

		// Token: 0x04001EDF RID: 7903
		public TISpaceShipState ship;

		// Token: 0x04001EE0 RID: 7904
		public ModuleDataEntry radiatorModule;
	}
}
