using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006AC RID: 1708
	public class BattleGroupReinforcementArrived : GameEvent
	{
		// Token: 0x060028AB RID: 10411 RVA: 0x000D9C1D File Offset: 0x000D7E1D
		public BattleGroupReinforcementArrived(int numReinforcements, TISpaceShipState ship)
		{
			this.battleGroupSize = numReinforcements;
			this.shipState = ship;
		}

		// Token: 0x04001EAB RID: 7851
		public int battleGroupSize;

		// Token: 0x04001EAC RID: 7852
		public TISpaceShipState shipState;
	}
}
