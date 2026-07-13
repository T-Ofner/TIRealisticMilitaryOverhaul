using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006C2 RID: 1730
	public class ShipPartDamageChange : GameEvent
	{
		// Token: 0x060028C1 RID: 10433 RVA: 0x000D9DD1 File Offset: 0x000D7FD1
		public ShipPartDamageChange(TISpaceShipState ship, ModuleDataEntry partData, bool partRepaired)
		{
			this.ship = ship;
			this.partData = partData;
			this.partRepaired = partRepaired;
		}

		// Token: 0x04001ED0 RID: 7888
		public TISpaceShipState ship;

		// Token: 0x04001ED1 RID: 7889
		public ModuleDataEntry partData;

		// Token: 0x04001ED2 RID: 7890
		public bool partRepaired;
	}
}
