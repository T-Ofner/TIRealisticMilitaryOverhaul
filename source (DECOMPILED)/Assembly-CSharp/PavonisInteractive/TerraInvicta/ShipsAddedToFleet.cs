using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000630 RID: 1584
	public class ShipsAddedToFleet : GameEvent
	{
		// Token: 0x06002828 RID: 10280 RVA: 0x000D92B1 File Offset: 0x000D74B1
		public ShipsAddedToFleet(TISpaceFleetState fleet)
		{
			this.fleet = fleet;
		}

		// Token: 0x04001E08 RID: 7688
		public TISpaceFleetState fleet;
	}
}
