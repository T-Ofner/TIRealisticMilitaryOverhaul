using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006D6 RID: 1750
	public class CombatManeuverComplete : GameEvent
	{
		// Token: 0x060028D5 RID: 10453 RVA: 0x000D9F94 File Offset: 0x000D8194
		public CombatManeuverComplete(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001EF9 RID: 7929
		public TISpaceShipState ship;
	}
}
