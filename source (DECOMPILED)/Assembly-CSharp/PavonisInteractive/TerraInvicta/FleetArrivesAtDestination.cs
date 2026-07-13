using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200062A RID: 1578
	public class FleetArrivesAtDestination : GameEvent
	{
		// Token: 0x06002822 RID: 10274 RVA: 0x000D922D File Offset: 0x000D742D
		public FleetArrivesAtDestination(TISpaceFleetState fleet, TIGameState destination, bool planetarySurfaceChange)
		{
			this.fleet = fleet;
			this.destination = destination;
			this.planetarySurfaceChange = planetarySurfaceChange;
		}

		// Token: 0x04001DFC RID: 7676
		public TISpaceFleetState fleet;

		// Token: 0x04001DFD RID: 7677
		public TIGameState destination;

		// Token: 0x04001DFE RID: 7678
		public bool planetarySurfaceChange;
	}
}
