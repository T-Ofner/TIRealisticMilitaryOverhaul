using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200061F RID: 1567
	public class AlienRegionEntityUpdated : GameEvent
	{
		// Token: 0x06002817 RID: 10263 RVA: 0x000D9157 File Offset: 0x000D7357
		public AlienRegionEntityUpdated(TIRegionAlienEntityState alienEntityState, TIRegionState region)
		{
			this.alienEntityState = alienEntityState;
			this.region = region;
		}

		// Token: 0x04001DEA RID: 7658
		public TIRegionAlienEntityState alienEntityState;

		// Token: 0x04001DEB RID: 7659
		public TIRegionState region;
	}
}
