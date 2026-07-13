using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006D5 RID: 1749
	public class CombatCollisionAvoidanceStatusChange : GameEvent
	{
		// Token: 0x060028D4 RID: 10452 RVA: 0x000D9F85 File Offset: 0x000D8185
		public CombatCollisionAvoidanceStatusChange(TISpaceShipState ship)
		{
			this.ship = ship;
		}

		// Token: 0x04001EF8 RID: 7928
		public TISpaceShipState ship;
	}
}
