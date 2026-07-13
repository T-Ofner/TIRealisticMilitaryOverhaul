using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200065A RID: 1626
	public class RegionStateSelected : GameEvent
	{
		// Token: 0x06002854 RID: 10324 RVA: 0x000D960B File Offset: 0x000D780B
		public RegionStateSelected(TIRegionState region)
		{
			this.region = region;
		}

		// Token: 0x04001E4B RID: 7755
		public TIRegionState region;
	}
}
