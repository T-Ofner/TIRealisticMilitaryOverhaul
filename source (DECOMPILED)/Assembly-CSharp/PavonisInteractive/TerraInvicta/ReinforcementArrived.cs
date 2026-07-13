using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006AD RID: 1709
	public class ReinforcementArrived : GameEvent
	{
		// Token: 0x060028AC RID: 10412 RVA: 0x000D9C33 File Offset: 0x000D7E33
		public ReinforcementArrived(TISpaceShipState ship)
		{
			this.shipState = ship;
		}

		// Token: 0x04001EAD RID: 7853
		public TISpaceShipState shipState;
	}
}
