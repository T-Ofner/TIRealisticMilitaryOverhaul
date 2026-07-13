using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006B3 RID: 1715
	public class ShipDamageGoesOutTheOtherSide : GameEvent
	{
		// Token: 0x060028B2 RID: 10418 RVA: 0x000D9C9B File Offset: 0x000D7E9B
		public ShipDamageGoesOutTheOtherSide(TISpaceShipState ship, ArmorFacing facing)
		{
			this.ship = ship;
			this.facing = facing;
		}

		// Token: 0x04001EB5 RID: 7861
		public TISpaceShipState ship;

		// Token: 0x04001EB6 RID: 7862
		public ArmorFacing facing;
	}
}
