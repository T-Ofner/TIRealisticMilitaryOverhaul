using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006BC RID: 1724
	public class ShipWeaponFired : GameEvent
	{
		// Token: 0x060028BB RID: 10427 RVA: 0x000D9D54 File Offset: 0x000D7F54
		public ShipWeaponFired(TISpaceShipState ship, ModuleDataEntry weaponData)
		{
			this.ship = ship;
			this.weaponData = weaponData;
		}

		// Token: 0x04001EC5 RID: 7877
		public TISpaceShipState ship;

		// Token: 0x04001EC6 RID: 7878
		public ModuleDataEntry weaponData;
	}
}
