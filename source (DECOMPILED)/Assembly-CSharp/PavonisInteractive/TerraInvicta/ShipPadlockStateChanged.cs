using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006D7 RID: 1751
	public class ShipPadlockStateChanged : GameEvent
	{
		// Token: 0x060028D6 RID: 10454 RVA: 0x000D9FA3 File Offset: 0x000D81A3
		public ShipPadlockStateChanged(bool padlockEnabled)
		{
			this.padlockEnabled = padlockEnabled;
		}

		// Token: 0x04001EFA RID: 7930
		public bool padlockEnabled;
	}
}
