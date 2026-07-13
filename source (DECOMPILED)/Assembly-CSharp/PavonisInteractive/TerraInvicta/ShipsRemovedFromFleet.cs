using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000631 RID: 1585
	public class ShipsRemovedFromFleet : GameEvent
	{
		// Token: 0x06002829 RID: 10281 RVA: 0x000D92C0 File Offset: 0x000D74C0
		public ShipsRemovedFromFleet(TISpaceFleetState fleet, TISpaceFleetState gainingFleet)
		{
			this.fleet = fleet;
			this.gainingFleet = gainingFleet;
		}

		// Token: 0x04001E09 RID: 7689
		public TISpaceFleetState fleet;

		// Token: 0x04001E0A RID: 7690
		public TISpaceFleetState gainingFleet;
	}
}
