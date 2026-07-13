using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000662 RID: 1634
	public class FleetSelectedEvent : GameEvent
	{
		// Token: 0x0600285C RID: 10332 RVA: 0x000D9683 File Offset: 0x000D7883
		public FleetSelectedEvent(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
		}

		// Token: 0x04001E53 RID: 7763
		public TISpaceFleetState fleet;
	}
}
