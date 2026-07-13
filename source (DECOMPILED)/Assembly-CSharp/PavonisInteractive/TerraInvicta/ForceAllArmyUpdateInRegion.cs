using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200061A RID: 1562
	public class ForceAllArmyUpdateInRegion : GameEvent
	{
		// Token: 0x06002812 RID: 10258 RVA: 0x000D910C File Offset: 0x000D730C
		public ForceAllArmyUpdateInRegion(TIRegionState region)
		{
			this.region = region;
		}

		// Token: 0x04001DE5 RID: 7653
		public TIRegionState region;
	}
}
