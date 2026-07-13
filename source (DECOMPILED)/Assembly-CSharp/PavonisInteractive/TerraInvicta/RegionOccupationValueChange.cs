using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200060F RID: 1551
	public class RegionOccupationValueChange : GameEvent
	{
		// Token: 0x06002807 RID: 10247 RVA: 0x000D903D File Offset: 0x000D723D
		public RegionOccupationValueChange(TIRegionState region)
		{
			this.region = region;
		}

		// Token: 0x04001DD4 RID: 7636
		public TIRegionState region;
	}
}
