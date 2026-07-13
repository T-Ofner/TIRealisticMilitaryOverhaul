using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200061C RID: 1564
	public class ArmyTakesDamage : GameEvent
	{
		// Token: 0x06002814 RID: 10260 RVA: 0x000D912A File Offset: 0x000D732A
		public ArmyTakesDamage(TIArmyState state)
		{
			this.state = state;
		}

		// Token: 0x04001DE7 RID: 7655
		public TIArmyState state;
	}
}
