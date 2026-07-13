using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000608 RID: 1544
	public class AlienCrashdownInRegion : GameEvent
	{
		// Token: 0x06002800 RID: 10240 RVA: 0x000D8FCD File Offset: 0x000D71CD
		public AlienCrashdownInRegion(TIRegionState region)
		{
			this.region = region;
		}

		// Token: 0x04001DCC RID: 7628
		public TIRegionState region;
	}
}
