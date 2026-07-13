using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006C0 RID: 1728
	public class ShipDamageControlRotationStatusChanged : GameEvent
	{
		// Token: 0x060028BF RID: 10431 RVA: 0x000D9D9E File Offset: 0x000D7F9E
		public ShipDamageControlRotationStatusChanged(TISpaceShipState ship, bool isDamageControlEnabled)
		{
			this.ship = ship;
			this.damageControlEnabled = isDamageControlEnabled;
		}

		// Token: 0x04001ECB RID: 7883
		public TISpaceShipState ship;

		// Token: 0x04001ECC RID: 7884
		public bool damageControlEnabled;
	}
}
