using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200062B RID: 1579
	public class FleetUndocks : GameEvent
	{
		// Token: 0x06002823 RID: 10275 RVA: 0x000D924A File Offset: 0x000D744A
		public FleetUndocks(TISpaceFleetState fleet, TIGameState dockedLocation)
		{
			this.fleet = fleet;
			this.dockedLocation = dockedLocation;
		}

		// Token: 0x04001DFF RID: 7679
		public TISpaceFleetState fleet;

		// Token: 0x04001E00 RID: 7680
		public TIGameState dockedLocation;
	}
}
