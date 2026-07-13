using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006D8 RID: 1752
	public class CombatShipGroupChange : GameEvent
	{
		// Token: 0x060028D7 RID: 10455 RVA: 0x000D9FB2 File Offset: 0x000D81B2
		public CombatShipGroupChange(TISpaceShipState ship, int group)
		{
			this.ship = ship;
			this.group = group;
		}

		// Token: 0x04001EFB RID: 7931
		public TISpaceShipState ship;

		// Token: 0x04001EFC RID: 7932
		public int group;
	}
}
