using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200060E RID: 1550
	public class RegionXenoformingIntelUpdate : GameEvent
	{
		// Token: 0x06002806 RID: 10246 RVA: 0x000D9027 File Offset: 0x000D7227
		public RegionXenoformingIntelUpdate(TIFactionState faction, TIRegionState region)
		{
			this.faction = faction;
			this.region = region;
		}

		// Token: 0x04001DD2 RID: 7634
		public TIFactionState faction;

		// Token: 0x04001DD3 RID: 7635
		public TIRegionState region;
	}
}
