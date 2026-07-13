using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005FD RID: 1533
	public class RegionFlashEvent : GameEvent
	{
		// Token: 0x060027F5 RID: 10229 RVA: 0x000D8EFC File Offset: 0x000D70FC
		public RegionFlashEvent(TIRegionState region)
		{
			this.region = region;
		}

		// Token: 0x04001DC0 RID: 7616
		public TIRegionState region;
	}
}
