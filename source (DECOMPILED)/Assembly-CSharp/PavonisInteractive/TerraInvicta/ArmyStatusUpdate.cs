using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000615 RID: 1557
	public class ArmyStatusUpdate : GameEvent
	{
		// Token: 0x0600280D RID: 10253 RVA: 0x000D90AC File Offset: 0x000D72AC
		public ArmyStatusUpdate(TIArmyState army, TIGameState eventState = null)
		{
			this.army = army;
			this.eventState = eventState;
		}

		// Token: 0x04001DDD RID: 7645
		public TIArmyState army;

		// Token: 0x04001DDE RID: 7646
		public TIGameState eventState;
	}
}
