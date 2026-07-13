using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006A5 RID: 1701
	public class CombatSimulationUpdated : GameEvent
	{
		// Token: 0x060028A4 RID: 10404 RVA: 0x000D9B9F File Offset: 0x000D7D9F
		public CombatSimulationUpdated(SimulatedCombat simulatedCombat, float progress)
		{
			this.simulatedCombat = simulatedCombat;
			this.progress = progress;
		}

		// Token: 0x04001EA1 RID: 7841
		public SimulatedCombat simulatedCombat;

		// Token: 0x04001EA2 RID: 7842
		public float progress;
	}
}
