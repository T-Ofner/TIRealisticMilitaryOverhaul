using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006C8 RID: 1736
	public class ShipDestroyedWeaponExplosion : GameEvent
	{
		// Token: 0x060028C7 RID: 10439 RVA: 0x000D9E5C File Offset: 0x000D805C
		public ShipDestroyedWeaponExplosion(TISpaceShipState ship, ModuleDataEntry partExploding)
		{
			this.ship = ship;
			this.partExploding = partExploding;
		}

		// Token: 0x04001EDD RID: 7901
		public TISpaceShipState ship;

		// Token: 0x04001EDE RID: 7902
		public ModuleDataEntry partExploding;
	}
}
