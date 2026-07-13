using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006AF RID: 1711
	public class ShipPrimaryTargetSelected : GameEvent
	{
		// Token: 0x060028AE RID: 10414 RVA: 0x000D9C51 File Offset: 0x000D7E51
		public ShipPrimaryTargetSelected(TISpaceShipState ship, CombatTargetableState target)
		{
			this.ship = ship;
			this.target = target;
		}

		// Token: 0x04001EAF RID: 7855
		public TISpaceShipState ship;

		// Token: 0x04001EB0 RID: 7856
		public CombatTargetableState target;
	}
}
