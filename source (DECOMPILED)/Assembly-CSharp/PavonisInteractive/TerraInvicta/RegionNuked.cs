using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000606 RID: 1542
	public class RegionNuked : GameEvent
	{
		// Token: 0x060027FE RID: 10238 RVA: 0x000D8FAF File Offset: 0x000D71AF
		public RegionNuked(TIRegionState region)
		{
			this.region = region;
		}

		// Token: 0x04001DCA RID: 7626
		public TIRegionState region;
	}
}
