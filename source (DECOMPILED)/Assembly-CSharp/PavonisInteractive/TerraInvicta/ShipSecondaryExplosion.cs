using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006C7 RID: 1735
	public class ShipSecondaryExplosion : GameEvent
	{
		// Token: 0x060028C6 RID: 10438 RVA: 0x000D9E46 File Offset: 0x000D8046
		public ShipSecondaryExplosion(TISpaceShipState ship, ModuleDataEntry partExploding)
		{
			this.ship = ship;
			this.partExploding = partExploding;
		}

		// Token: 0x04001EDB RID: 7899
		public TISpaceShipState ship;

		// Token: 0x04001EDC RID: 7900
		public ModuleDataEntry partExploding;
	}
}
