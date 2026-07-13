using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006AA RID: 1706
	public class ShipEntersCombat : GameEvent
	{
		// Token: 0x060028A9 RID: 10409 RVA: 0x000D9BF1 File Offset: 0x000D7DF1
		public ShipEntersCombat(TISpaceCombatState combat, TISpaceShipState ship)
		{
			this.combatState = combat;
			this.shipState = ship;
		}

		// Token: 0x04001EA7 RID: 7847
		public TISpaceCombatState combatState;

		// Token: 0x04001EA8 RID: 7848
		public TISpaceShipState shipState;
	}
}
