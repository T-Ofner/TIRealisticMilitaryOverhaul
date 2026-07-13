using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006D1 RID: 1745
	public class ShipAIControlChange : GameEvent
	{
		// Token: 0x060028D0 RID: 10448 RVA: 0x000D9F2D File Offset: 0x000D812D
		public ShipAIControlChange(TISpaceShipState ship, bool AIInControl)
		{
			this.ship = ship;
			this.AIInControl = AIInControl;
		}

		// Token: 0x04001EF0 RID: 7920
		public TISpaceShipState ship;

		// Token: 0x04001EF1 RID: 7921
		public bool AIInControl;
	}
}
