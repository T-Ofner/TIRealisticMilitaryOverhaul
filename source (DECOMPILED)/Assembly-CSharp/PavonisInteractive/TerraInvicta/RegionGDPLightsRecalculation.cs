using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000607 RID: 1543
	public class RegionGDPLightsRecalculation : GameEvent
	{
		// Token: 0x060027FF RID: 10239 RVA: 0x000D8FBE File Offset: 0x000D71BE
		public RegionGDPLightsRecalculation(TIRegionState region)
		{
			this.region = region;
		}

		// Token: 0x04001DCB RID: 7627
		public TIRegionState region;
	}
}
