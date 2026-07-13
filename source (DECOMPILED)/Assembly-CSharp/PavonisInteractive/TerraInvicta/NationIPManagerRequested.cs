using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200066E RID: 1646
	public class NationIPManagerRequested : GameEvent
	{
		// Token: 0x06002869 RID: 10345 RVA: 0x000D97F9 File Offset: 0x000D79F9
		public NationIPManagerRequested(TINationState nation, TIRegionState region)
		{
			this.nation = nation;
			this.region = region;
		}

		// Token: 0x04001E62 RID: 7778
		public TINationState nation;

		// Token: 0x04001E63 RID: 7779
		public TIRegionState region;
	}
}
