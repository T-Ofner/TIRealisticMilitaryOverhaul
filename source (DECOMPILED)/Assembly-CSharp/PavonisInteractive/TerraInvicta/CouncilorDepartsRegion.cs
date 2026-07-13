using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005F2 RID: 1522
	public class CouncilorDepartsRegion : GameEvent
	{
		// Token: 0x060027EA RID: 10218 RVA: 0x000D8E10 File Offset: 0x000D7010
		public CouncilorDepartsRegion(TICouncilorState councilor, TIRegionState region)
		{
			this.councilor = councilor;
			this.region = region;
		}

		// Token: 0x04001DAB RID: 7595
		public TICouncilorState councilor;

		// Token: 0x04001DAC RID: 7596
		public TIRegionState region;
	}
}
