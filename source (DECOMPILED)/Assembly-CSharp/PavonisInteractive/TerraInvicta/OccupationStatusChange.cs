using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000610 RID: 1552
	public class OccupationStatusChange : GameEvent
	{
		// Token: 0x06002808 RID: 10248 RVA: 0x000D904C File Offset: 0x000D724C
		public OccupationStatusChange(TIRegionState region)
		{
			this.region = region;
		}

		// Token: 0x04001DD5 RID: 7637
		public TIRegionState region;
	}
}
