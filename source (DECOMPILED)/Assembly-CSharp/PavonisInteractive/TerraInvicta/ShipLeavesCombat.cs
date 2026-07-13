using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006AB RID: 1707
	public class ShipLeavesCombat : GameEvent
	{
		// Token: 0x060028AA RID: 10410 RVA: 0x000D9C07 File Offset: 0x000D7E07
		public ShipLeavesCombat(TISpaceCombatState combat, TISpaceShipState ship)
		{
			this.combatState = combat;
			this.shipState = ship;
		}

		// Token: 0x04001EA9 RID: 7849
		public TISpaceCombatState combatState;

		// Token: 0x04001EAA RID: 7850
		public TISpaceShipState shipState;
	}
}
