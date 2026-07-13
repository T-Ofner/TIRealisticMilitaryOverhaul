using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006BB RID: 1723
	public class ShipWeaponModeChanged : GameEvent
	{
		// Token: 0x060028BA RID: 10426 RVA: 0x000D9D3E File Offset: 0x000D7F3E
		public ShipWeaponModeChanged(TISpaceShipState ship, ModuleDataEntry weaponData)
		{
			this.ship = ship;
			this.weaponData = weaponData;
		}

		// Token: 0x04001EC3 RID: 7875
		public TISpaceShipState ship;

		// Token: 0x04001EC4 RID: 7876
		public ModuleDataEntry weaponData;
	}
}
