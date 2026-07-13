using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006BF RID: 1727
	public class CombatShipPropulsionValuesUpdated : GameEvent
	{
		// Token: 0x060028BE RID: 10430 RVA: 0x000D9D8F File Offset: 0x000D7F8F
		public CombatShipPropulsionValuesUpdated(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001ECA RID: 7882
		public TISpaceShipState ship;
	}
}
