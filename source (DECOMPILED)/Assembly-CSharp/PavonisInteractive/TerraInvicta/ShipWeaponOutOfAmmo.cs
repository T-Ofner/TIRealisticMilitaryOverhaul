using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006BD RID: 1725
	public class ShipWeaponOutOfAmmo : GameEvent
	{
		// Token: 0x060028BC RID: 10428 RVA: 0x000D9D6A File Offset: 0x000D7F6A
		public ShipWeaponOutOfAmmo(TISpaceShipState shipState, ModuleDataEntry weaponData)
		{
			this.shipState = shipState;
			this.weaponData = weaponData;
		}

		// Token: 0x04001EC7 RID: 7879
		public TISpaceShipState shipState;

		// Token: 0x04001EC8 RID: 7880
		public ModuleDataEntry weaponData;
	}
}
