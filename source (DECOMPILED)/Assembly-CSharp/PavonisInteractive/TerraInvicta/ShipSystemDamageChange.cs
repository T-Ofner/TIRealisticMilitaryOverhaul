using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006C1 RID: 1729
	public class ShipSystemDamageChange : GameEvent
	{
		// Token: 0x060028C0 RID: 10432 RVA: 0x000D9DB4 File Offset: 0x000D7FB4
		public ShipSystemDamageChange(TISpaceShipState ship, ShipSystem system, bool systemRepaired)
		{
			this.ship = ship;
			this.system = system;
			this.systemRepaired = systemRepaired;
		}

		// Token: 0x04001ECD RID: 7885
		public TISpaceShipState ship;

		// Token: 0x04001ECE RID: 7886
		public ShipSystem system;

		// Token: 0x04001ECF RID: 7887
		public bool systemRepaired;
	}
}
