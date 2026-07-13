using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000676 RID: 1654
	public class FleetTargetSelectedEvent : GameEvent
	{
		// Token: 0x06002871 RID: 10353 RVA: 0x000D988D File Offset: 0x000D7A8D
		public FleetTargetSelectedEvent(TISpaceFleetState targetedFleet)
		{
			this.targetedFleet = targetedFleet;
		}

		// Token: 0x04001E6E RID: 7790
		public TISpaceFleetState targetedFleet;
	}
}
