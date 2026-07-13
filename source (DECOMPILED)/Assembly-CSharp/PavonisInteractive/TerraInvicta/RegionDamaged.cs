using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000605 RID: 1541
	public class RegionDamaged : GameEvent
	{
		// Token: 0x060027FD RID: 10237 RVA: 0x000D8FA0 File Offset: 0x000D71A0
		public RegionDamaged(TIRegionState region)
		{
			this.region = region;
		}

		// Token: 0x04001DC9 RID: 7625
		public TIRegionState region;
	}
}
