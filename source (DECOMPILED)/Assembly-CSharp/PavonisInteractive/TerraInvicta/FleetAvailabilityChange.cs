using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000628 RID: 1576
	public class FleetAvailabilityChange : GameEvent
	{
		// Token: 0x06002820 RID: 10272 RVA: 0x000D920F File Offset: 0x000D740F
		public FleetAvailabilityChange(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
		}

		// Token: 0x04001DFA RID: 7674
		public TISpaceFleetState fleet;
	}
}
