using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006CA RID: 1738
	public class ShipDestroyed : GameEvent
	{
		// Token: 0x060028C9 RID: 10441 RVA: 0x000D9E88 File Offset: 0x000D8088
		public ShipDestroyed(TISpaceShipState ship, TIGameState killer = null, TIShipWeaponTemplate killerWeapon = null, TIDateTime timeOfDeath = null)
		{
			this.ship = ship;
			this.killer = killer;
			this.killerWeapon = killerWeapon;
			this.timeOfDeath = timeOfDeath;
		}

		// Token: 0x04001EE1 RID: 7905
		public TISpaceShipState ship;

		// Token: 0x04001EE2 RID: 7906
		public TIGameState killer;

		// Token: 0x04001EE3 RID: 7907
		public TIShipWeaponTemplate killerWeapon;

		// Token: 0x04001EE4 RID: 7908
		public TIDateTime timeOfDeath;
	}
}
