using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200077A RID: 1914
	public struct EventStateCooldownData
	{
		// Token: 0x06003BE4 RID: 15332 RVA: 0x0016ADB4 File Offset: 0x00168FB4
		public EventStateCooldownData(TIGameState coolingState, float cooldown_months)
		{
			this.coolingState = coolingState;
			this.cooldown_months = cooldown_months;
		}

		// Token: 0x040025D4 RID: 9684
		public TIGameState coolingState;

		// Token: 0x040025D5 RID: 9685
		public float cooldown_months;
	}
}
